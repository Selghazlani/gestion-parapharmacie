using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    // Module 3 : clients, historique et fidélité
    [Authorize(Roles = Roles.Tous)]
    public class ClientsController : Controller
    {
        private const string Champs = "Id,Nom,Prenom,Telephone,Email,Adresse,Ville";

        private readonly ParapharmacieContext _context;

        public ClientsController(ParapharmacieContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? recherche, string? tri)
        {
            IQueryable<Client> clients = _context.Clients;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                clients = clients.Where(c => c.Nom.Contains(recherche)
                    || c.Prenom.Contains(recherche)
                    || c.Telephone.Contains(recherche)
                    || (c.Ville != null && c.Ville.Contains(recherche)));
            }

            clients = tri == "points"
                ? clients.OrderByDescending(c => c.PointsFidelite)
                : clients.OrderBy(c => c.Nom);

            ViewData["Recherche"] = recherche;
            ViewData["Tri"] = tri;
            return View(await clients.ToListAsync());
        }

        // Fiche client : historique des achats et offres personnalisées
        public async Task<IActionResult> Details(int? id)
        {
            var client = await _context.Clients
                .Include(c => c.Ventes.Where(v => v.Statut == StatutVente.Validee))
                .FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();

            var aujourdhui = DateTime.Today;
            ViewBag.Offres = await _context.Offres
                .Where(o => o.DateDebut <= aujourdhui && o.DateFin >= aujourdhui
                            && o.PointsMinimum <= client.PointsFidelite)
                .OrderByDescending(o => o.Pourcentage)
                .ToListAsync();

            return View(client);
        }

        public IActionResult Create()
        {
            return View("Edit", new Client());
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind(Champs)] Client formulaire)
        {
            if (!ModelState.IsValid) return View(formulaire);

            if (formulaire.Id == 0)
            {
                _context.Clients.Add(formulaire);
            }
            else
            {
                var client = await _context.Clients.FindAsync(formulaire.Id);
                if (client == null) return NotFound();

                // Les points et la date d'inscription ne sont pas modifiables
                client.Nom = formulaire.Nom;
                client.Prenom = formulaire.Prenom;
                client.Telephone = formulaire.Telephone;
                client.Email = formulaire.Email;
                client.Adresse = formulaire.Adresse;
                client.Ville = formulaire.Ville;
            }
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Client enregistré.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _context.Ventes.AnyAsync(v => v.ClientId == id))
            {
                TempData["Erreur"] = "Impossible de supprimer un client qui possède un historique d'achats.";
                return RedirectToAction(nameof(Index));
            }

            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Client supprimé.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
