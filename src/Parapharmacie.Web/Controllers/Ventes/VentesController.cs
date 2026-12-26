using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    // Module 2 : brouillon -> ajout de lignes -> validation -> facture
    [Authorize(Roles = Roles.Tous)]
    public class VentesController : Controller
    {
        private readonly ParapharmacieContext _context;

        public VentesController(ParapharmacieContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? du, DateTime? au)
        {
            IQueryable<Vente> ventes = _context.Ventes.Include(v => v.Client);

            if (du != null) ventes = ventes.Where(v => v.DateVente >= du.Value.Date);
            if (au != null) ventes = ventes.Where(v => v.DateVente < au.Value.Date.AddDays(1));

            ViewData["Du"] = du?.ToString("yyyy-MM-dd");
            ViewData["Au"] = au?.ToString("yyyy-MM-dd");

            return View(await ventes.OrderByDescending(v => v.DateVente).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            var clients = await _context.Clients.OrderBy(c => c.Nom).ToListAsync();
            ViewData["ClientId"] = new SelectList(clients, "Id", "NomComplet");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientId")] Vente vente)
        {
            vente.Vendeur = User.Identity!.Name!;
            _context.Ventes.Add(vente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = vente.Id });
        }

        public async Task<IActionResult> Details(int? id)
        {
            var vente = await ChargerVente(id);
            if (vente == null) return NotFound();

            if (vente.Statut == StatutVente.Brouillon)
            {
                // Aperçu des totaux avec la remise qui sera appliquée
                vente.RemiseFidelite = await CalculerRemiseFidelite(vente.Client);
                vente.CalculerTotaux();

                var produits = await _context.Produits
                    .Where(p => p.QuantiteStock > 0)
                    .OrderBy(p => p.Nom)
                    .ToListAsync();
                ViewData["ProduitId"] = new SelectList(
                    produits.Select(p => new
                    {
                        p.Id,
                        Libelle = $"{p.Nom} - {p.PrixVente:0.00} DH (stock : {p.QuantiteStock})"
                    }), "Id", "Libelle");
            }
            return View(vente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterLigne(int id, int produitId, int quantite)
        {
            var vente = await ChargerVente(id);
            if (vente == null || vente.Statut != StatutVente.Brouillon) return NotFound();

            var produit = await _context.Produits.FindAsync(produitId);
            var ligne = vente.Lignes.FirstOrDefault(l => l.ProduitId == produitId);
            var total = (long)(ligne?.Quantite ?? 0) + quantite;

            if (produit == null || quantite <= 0)
            {
                TempData["Erreur"] = "Choisissez un produit et une quantité positive.";
            }
            else if (produit.DatePeremption < DateTime.Today)
            {
                TempData["Erreur"] = $"{produit.Nom} est périmé : vente interdite.";
            }
            else if (total > produit.QuantiteStock)
            {
                TempData["Erreur"] = $"Stock insuffisant : {produit.QuantiteStock} unité(s) de {produit.Nom}.";
            }
            else if (ligne != null)
            {
                ligne.Quantite = (int)total;
                await _context.SaveChangesAsync();
            }
            else
            {
                vente.Lignes.Add(new LigneVente
                {
                    ProduitId = produit.Id,
                    Quantite = quantite,
                    PrixUnitaire = produit.PrixVente,
                    RemisePourcentage = produit.Remise
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RetirerLigne(int id, int ligneId)
        {
            var ligne = await _context.LignesVente
                .Include(l => l.Vente)
                .FirstOrDefaultAsync(l => l.Id == ligneId && l.VenteId == id);
            if (ligne == null || ligne.Vente!.Statut != StatutVente.Brouillon) return NotFound();

            _context.LignesVente.Remove(ligne);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // Validation : contrôle du stock, sortie des produits, points de fidélité.
        // Un seul SaveChangesAsync : tout est enregistré ou rien ne l'est.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Valider(int id)
        {
            var vente = await ChargerVente(id);
            if (vente == null || vente.Statut != StatutVente.Brouillon) return NotFound();

            if (!vente.Lignes.Any())
            {
                TempData["Erreur"] = "La vente ne contient aucun produit.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Recontrôle la péremption au moment de valider : le produit peut avoir
            // expiré depuis son ajout au brouillon de vente.
            var perime = vente.Lignes.FirstOrDefault(l => l.Produit!.DatePeremption < DateTime.Today);
            if (perime != null)
            {
                TempData["Erreur"] = $"{perime.Produit!.Nom} est périmé : validation de la vente interdite.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var manquant = vente.Lignes.FirstOrDefault(l => l.Quantite > l.Produit!.QuantiteStock);
            if (manquant != null)
            {
                TempData["Erreur"] = $"Stock insuffisant pour {manquant.Produit!.Nom}.";
                return RedirectToAction(nameof(Details), new { id });
            }

            vente.DateVente = DateTime.Now;
            vente.RemiseFidelite = await CalculerRemiseFidelite(vente.Client);
            vente.CalculerTotaux();
            vente.Statut = StatutVente.Validee;

            foreach (var ligne in vente.Lignes)
            {
                ligne.Produit!.QuantiteStock -= ligne.Quantite;
                _context.MouvementsStock.Add(new MouvementStock
                {
                    ProduitId = ligne.ProduitId,
                    Type = TypeMouvement.Sortie,
                    Quantite = -ligne.Quantite,
                    Motif = $"Vente {vente.NumeroFacture}"
                });
            }

            if (vente.Client != null)
            {
                vente.PointsGagnes = (int)(vente.TotalNet / 10);
                vente.Client.PointsFidelite += vente.PointsGagnes;
            }

            await _context.SaveChangesAsync();
            TempData["Succes"] = "Vente validée, facture générée.";
            return RedirectToAction(nameof(Facture), new { id });
        }

        // Annulation : le gérant remet les produits en stock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var vente = await ChargerVente(id);
            if (vente == null || vente.Statut == StatutVente.Annulee) return NotFound();

            if (vente.Statut == StatutVente.Validee)
            {
                if (!User.IsInRole(Roles.Gerant)) return Forbid();

                foreach (var ligne in vente.Lignes)
                {
                    ligne.Produit!.QuantiteStock += ligne.Quantite;
                    _context.MouvementsStock.Add(new MouvementStock
                    {
                        ProduitId = ligne.ProduitId,
                        Type = TypeMouvement.Entree,
                        Quantite = ligne.Quantite,
                        Motif = $"Annulation {vente.NumeroFacture}"
                    });
                }
                if (vente.Client != null)
                {
                    vente.Client.PointsFidelite = Math.Max(0, vente.Client.PointsFidelite - vente.PointsGagnes);
                }
            }

            vente.Statut = StatutVente.Annulee;
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Vente annulée.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Facture(int? id)
        {
            var vente = await ChargerVente(id);
            if (vente == null || vente.Statut != StatutVente.Validee) return NotFound();
            return View(vente);
        }

        private async Task<Vente?> ChargerVente(int? id)
        {
            return await _context.Ventes
                .Include(v => v.Client)
                .Include(v => v.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        // La meilleure remise entre le niveau de fidélité et les offres actives
        private async Task<int> CalculerRemiseFidelite(Client? client)
        {
            if (client == null) return 0;

            var aujourdhui = DateTime.Today;
            var offre = await _context.Offres
                .Where(o => o.DateDebut <= aujourdhui && o.DateFin >= aujourdhui
                            && o.PointsMinimum <= client.PointsFidelite)
                .OrderByDescending(o => o.Pourcentage)
                .FirstOrDefaultAsync();

            return Math.Max(client.RemiseNiveau, offre?.Pourcentage ?? 0);
        }
    }
}
