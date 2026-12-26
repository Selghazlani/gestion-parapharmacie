using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    // Module 4 : brouillon -> envoyée -> reçue (entrée en stock)
    [Authorize(Roles = Roles.Gerant)]
    public class CommandesController : Controller
    {
        private readonly ParapharmacieContext _context;

        public CommandesController(ParapharmacieContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(StatutCommande? statut)
        {
            IQueryable<CommandeFournisseur> commandes = _context.CommandesFournisseurs
                .Include(c => c.Fournisseur)
                .Include(c => c.Lignes);

            if (statut != null) commandes = commandes.Where(c => c.Statut == statut);

            ViewData["Statut"] = statut;
            return View(await commandes.OrderByDescending(c => c.DateCommande).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            ViewData["FournisseurId"] = new SelectList(
                await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(), "Id", "Nom");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FournisseurId")] CommandeFournisseur commande)
        {
            if (!await _context.Fournisseurs.AnyAsync(f => f.Id == commande.FournisseurId))
            {
                TempData["Erreur"] = "Choisissez un fournisseur.";
                return RedirectToAction(nameof(Create));
            }
            _context.CommandesFournisseurs.Add(commande);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = commande.Id });
        }

        public async Task<IActionResult> Details(int? id)
        {
            var commande = await ChargerCommande(id);
            if (commande == null) return NotFound();

            if (commande.Statut == StatutCommande.Brouillon)
            {
                var produits = await _context.Produits.OrderBy(p => p.Nom).ToListAsync();
                ViewData["ProduitId"] = new SelectList(
                    produits.Select(p => new
                    {
                        p.Id,
                        Libelle = $"{p.Nom} (stock : {p.QuantiteStock}, seuil : {p.SeuilAlerte})"
                    }), "Id", "Libelle");
            }
            return View(commande);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterLigne(int id, int produitId, int quantite)
        {
            var commande = await ChargerCommande(id);
            if (commande == null || commande.Statut != StatutCommande.Brouillon) return NotFound();

            var produit = await _context.Produits.FindAsync(produitId);
            if (produit == null || quantite <= 0 || quantite > 10000)
            {
                TempData["Erreur"] = "Choisissez un produit et une quantité entre 1 et 10000.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var ligne = commande.Lignes.FirstOrDefault(l => l.ProduitId == produitId);
            if (ligne != null)
            {
                ligne.Quantite += quantite;
            }
            else
            {
                commande.Lignes.Add(new LigneCommande
                {
                    ProduitId = produitId,
                    Quantite = quantite,
                    PrixAchat = produit.PrixAchat
                });
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // Ajoute en une fois tous les produits sous le seuil d'alerte
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reapprovisionner(int id)
        {
            var commande = await ChargerCommande(id);
            if (commande == null || commande.Statut != StatutCommande.Brouillon) return NotFound();

            var faibles = await _context.Produits
                .Where(p => p.QuantiteStock <= p.SeuilAlerte)
                .ToListAsync();
            var dejaPresents = commande.Lignes.Select(l => l.ProduitId).ToList();

            foreach (var produit in faibles.Where(p => !dejaPresents.Contains(p.Id)))
            {
                commande.Lignes.Add(new LigneCommande
                {
                    ProduitId = produit.Id,
                    Quantite = Math.Max(1, produit.SeuilAlerte * 3 - produit.QuantiteStock),
                    PrixAchat = produit.PrixAchat
                });
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RetirerLigne(int id, int ligneId)
        {
            var ligne = await _context.LignesCommande
                .Include(l => l.CommandeFournisseur)
                .FirstOrDefaultAsync(l => l.Id == ligneId && l.CommandeFournisseurId == id);
            if (ligne == null || ligne.CommandeFournisseur!.Statut != StatutCommande.Brouillon) return NotFound();

            _context.LignesCommande.Remove(ligne);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Envoyer(int id)
        {
            var commande = await ChargerCommande(id);
            if (commande == null || commande.Statut != StatutCommande.Brouillon) return NotFound();

            if (!commande.Lignes.Any())
            {
                TempData["Erreur"] = "La commande est vide.";
            }
            else
            {
                commande.Statut = StatutCommande.Envoyee;
                commande.DateCommande = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Commande envoyée au fournisseur.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // Réception : quantites[idLigne] = quantité réellement livrée
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recevoir(int id, Dictionary<int, int> quantites)
        {
            var commande = await ChargerCommande(id);
            if (commande == null || commande.Statut != StatutCommande.Envoyee) return NotFound();

            if (quantites.Values.Any(q => q < 0 || q > 10000))
            {
                TempData["Erreur"] = "Les quantités reçues doivent être comprises entre 0 et 10000.";
                return RedirectToAction(nameof(Details), new { id });
            }

            foreach (var ligne in commande.Lignes)
            {
                ligne.QuantiteRecue = quantites.GetValueOrDefault(ligne.Id);
                if (ligne.QuantiteRecue == 0) continue;

                ligne.Produit!.QuantiteStock += ligne.QuantiteRecue;
                _context.MouvementsStock.Add(new MouvementStock
                {
                    ProduitId = ligne.ProduitId,
                    Type = TypeMouvement.Entree,
                    Quantite = ligne.QuantiteRecue,
                    Motif = $"Réception {commande.Numero}"
                });
            }

            commande.Statut = StatutCommande.Recue;
            commande.DateReception = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Réception enregistrée, stock mis à jour.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var commande = await ChargerCommande(id);
            if (commande == null || commande.Statut == StatutCommande.Recue) return NotFound();

            commande.Statut = StatutCommande.Annulee;
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Commande annulée.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<CommandeFournisseur?> ChargerCommande(int? id)
        {
            return await _context.CommandesFournisseurs
                .Include(c => c.Fournisseur)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
