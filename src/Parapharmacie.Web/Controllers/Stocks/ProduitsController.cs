using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    // Module 1 : le vendeur consulte, le gérant modifie
    [Authorize(Roles = Roles.Tous)]
    public class ProduitsController : Controller
    {
        private const string Champs =
            "Id,Reference,Nom,Description,PrixAchat,PrixVente,QuantiteStock,SeuilAlerte,Remise,DatePeremption,CategorieId";

        private readonly ParapharmacieContext _context;

        public ProduitsController(ParapharmacieContext context)
        {
            _context = context;
        }

        // GET: Produits?recherche=&categorieId=&tri=&stockFaible=
        public async Task<IActionResult> Index(string? recherche, int? categorieId, string? tri, bool stockFaible)
        {
            IQueryable<Produit> produits = _context.Produits.Include(p => p.Categorie);

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                produits = produits.Where(p => p.Nom.Contains(recherche) || p.Reference.Contains(recherche));
            }
            if (categorieId != null)
            {
                produits = produits.Where(p => p.CategorieId == categorieId);
            }
            if (stockFaible)
            {
                produits = produits.Where(p => p.QuantiteStock <= p.SeuilAlerte);
            }

            produits = tri switch
            {
                "stock" => produits.OrderBy(p => p.QuantiteStock),
                "prix" => produits.OrderByDescending(p => p.PrixVente),
                _ => produits.OrderBy(p => p.Nom)
            };

            ViewData["Recherche"] = recherche;
            ViewData["Tri"] = tri;
            ViewData["StockFaible"] = stockFaible;
            ViewData["Categories"] = new SelectList(
                await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", categorieId);

            return View(await produits.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _context.Produits
                .Include(p => p.Categorie)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (produit == null) return NotFound();

            ViewBag.Mouvements = await _context.MouvementsStock
                .Where(m => m.ProduitId == id)
                .OrderByDescending(m => m.Date)
                .Take(20)
                .ToListAsync();

            return View(produit);
        }

        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Create()
        {
            await ChargerCategories();
            return View(new Produit());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Create([Bind(Champs)] Produit produit)
        {
            await VerifierReference(produit);
            if (ModelState.IsValid)
            {
                if (produit.QuantiteStock > 0)
                {
                    _context.MouvementsStock.Add(new MouvementStock
                    {
                        Produit = produit,
                        Type = TypeMouvement.Entree,
                        Quantite = produit.QuantiteStock,
                        Motif = "Stock initial"
                    });
                }
                _context.Produits.Add(produit);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Produit ajouté.";
                return RedirectToAction(nameof(Index));
            }
            await ChargerCategories(produit.CategorieId);
            return View(produit);
        }

        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return NotFound();

            await ChargerCategories(produit.CategorieId);
            return View(produit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Edit(int id, [Bind(Champs)] Produit produit)
        {
            if (id != produit.Id) return NotFound();

            await VerifierReference(produit);
            if (ModelState.IsValid)
            {
                var existant = await _context.Produits.FindAsync(id);
                if (existant == null) return NotFound();

                // Toute correction manuelle du stock est tracée
                var ecart = produit.QuantiteStock - existant.QuantiteStock;
                if (ecart != 0)
                {
                    _context.MouvementsStock.Add(new MouvementStock
                    {
                        ProduitId = id,
                        Type = TypeMouvement.Ajustement,
                        Quantite = ecart,
                        Motif = "Correction d'inventaire"
                    });
                }

                _context.Entry(existant).CurrentValues.SetValues(produit);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Produit modifié.";
                return RedirectToAction(nameof(Index));
            }
            await ChargerCategories(produit.CategorieId);
            return View(produit);
        }

        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _context.Produits
                .Include(p => p.Categorie)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (produit == null) return NotFound();

            return View(produit);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var utilise = await _context.LignesVente.AnyAsync(l => l.ProduitId == id)
                          || await _context.LignesCommande.AnyAsync(l => l.ProduitId == id);
            if (utilise)
            {
                TempData["Erreur"] = "Impossible de supprimer : ce produit figure dans des ventes ou des commandes.";
                return RedirectToAction(nameof(Index));
            }

            var produit = await _context.Produits.FindAsync(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Produit supprimé.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerCategories(int? selection = null)
        {
            ViewData["CategorieId"] = new SelectList(
                await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", selection);
        }

        private async Task VerifierReference(Produit produit)
        {
            if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference && p.Id != produit.Id))
            {
                ModelState.AddModelError(nameof(Produit.Reference), "Cette référence existe déjà.");
            }
        }
    }
}
