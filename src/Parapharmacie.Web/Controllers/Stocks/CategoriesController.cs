using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    [Authorize(Roles = Roles.Gerant)]
    public class CategoriesController : Controller
    {
        private readonly ParapharmacieContext _context;

        public CategoriesController(ParapharmacieContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Categories
                .Include(c => c.Produits)
                .OrderBy(c => c.Nom)
                .ToListAsync());
        }

        public IActionResult Create()
        {
            return View("Edit", new Categorie());
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null) return NotFound();
            return View(categorie);
        }

        // Une seule action POST pour l'ajout (Id = 0) et la modification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Nom,Description")] Categorie categorie)
        {
            if (await _context.Categories.AnyAsync(c => c.Nom == categorie.Nom && c.Id != categorie.Id))
            {
                ModelState.AddModelError(nameof(Categorie.Nom), "Cette catégorie existe déjà.");
            }
            if (!ModelState.IsValid) return View(categorie);

            _context.Categories.Update(categorie);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Catégorie enregistrée.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _context.Produits.AnyAsync(p => p.CategorieId == id))
            {
                TempData["Erreur"] = "Impossible de supprimer une catégorie qui contient des produits.";
                return RedirectToAction(nameof(Index));
            }

            var categorie = await _context.Categories.FindAsync(id);
            if (categorie != null)
            {
                _context.Categories.Remove(categorie);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Catégorie supprimée.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
