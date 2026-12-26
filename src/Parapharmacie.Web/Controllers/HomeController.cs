using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ParapharmacieContext _context;

        public HomeController(ParapharmacieContext context)
        {
            _context = context;
        }

        // Tableau de bord
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true
                || !(User.IsInRole(Roles.Gerant) || User.IsInRole(Roles.Vendeur)))
            {
                return View("Accueil");
            }

            var aujourdhui = DateTime.Today;
            var debutMois = new DateTime(aujourdhui.Year, aujourdhui.Month, 1);
            var limitePeremption = aujourdhui.AddDays(90);

            var ventesMois = await _context.Ventes
                .Where(v => v.Statut == StatutVente.Validee && v.DateVente >= debutMois)
                .ToListAsync();

            ViewBag.CaJour = ventesMois.Where(v => v.DateVente >= aujourdhui).Sum(v => v.TotalNet);
            ViewBag.CaMois = ventesMois.Sum(v => v.TotalNet);
            ViewBag.NbVentesMois = ventesMois.Count;
            ViewBag.NbClients = await _context.Clients.CountAsync();

            ViewBag.StocksFaibles = await _context.Produits
                .Where(p => p.QuantiteStock <= p.SeuilAlerte)
                .OrderBy(p => p.QuantiteStock)
                .ToListAsync();

            ViewBag.Peremptions = await _context.Produits
                .Where(p => p.DatePeremption != null && p.DatePeremption <= limitePeremption)
                .OrderBy(p => p.DatePeremption)
                .ToListAsync();

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
