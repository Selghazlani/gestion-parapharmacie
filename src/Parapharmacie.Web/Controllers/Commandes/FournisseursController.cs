using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    // Module 4 : fournisseurs
    [Authorize(Roles = Roles.Gerant)]
    public class FournisseursController : Controller
    {
        private readonly ParapharmacieContext _context;

        public FournisseursController(ParapharmacieContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Fournisseurs
                .Include(f => f.Commandes)
                .OrderBy(f => f.Nom)
                .ToListAsync());
        }

        public IActionResult Create()
        {
            return View("Edit", new Fournisseur());
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null) return NotFound();
            return View(fournisseur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [Bind("Id,Nom,Telephone,Email,Adresse,Ville")] Fournisseur fournisseur)
        {
            if (!ModelState.IsValid) return View(fournisseur);

            _context.Fournisseurs.Update(fournisseur);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Fournisseur enregistré.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _context.CommandesFournisseurs.AnyAsync(c => c.FournisseurId == id))
            {
                TempData["Erreur"] = "Impossible de supprimer un fournisseur qui a des commandes.";
                return RedirectToAction(nameof(Index));
            }

            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur != null)
            {
                _context.Fournisseurs.Remove(fournisseur);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Fournisseur supprimé.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
