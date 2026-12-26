using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    [Authorize(Roles = Roles.Tous)]
    public class OffresController : Controller
    {
        private readonly ParapharmacieContext _context;

        public OffresController(ParapharmacieContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Offres.OrderByDescending(o => o.DateFin).ToListAsync());
        }

        [Authorize(Roles = Roles.Gerant)]
        public IActionResult Create()
        {
            return View("Edit", new Offre());
        }

        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Edit(int? id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();
            return View(offre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Edit(
            [Bind("Id,Titre,Description,Pourcentage,PointsMinimum,DateDebut,DateFin")] Offre offre)
        {
            if (!ModelState.IsValid) return View(offre);

            _context.Offres.Update(offre);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Offre enregistrée.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Gerant)]
        public async Task<IActionResult> Delete(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre != null)
            {
                _context.Offres.Remove(offre);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Offre supprimée.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
