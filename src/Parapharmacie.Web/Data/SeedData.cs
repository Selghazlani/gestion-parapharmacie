using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Areas.Identity.Data;
using Parapharmacie.Web.Models;

namespace Parapharmacie.Web.Data
{
    public static class SeedData
    {
        // Applique les migrations puis crée les rôles, les comptes et les données de démonstration
        public static async Task InitialiserAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var config = app.Configuration;

            var identite = services.GetRequiredService<ApplicationDbContext>();
            var metier = services.GetRequiredService<ParapharmacieContext>();

            // Équivalent de Update-Database pour les deux contextes
            await identite.Database.MigrateAsync();
            await metier.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { Roles.Gerant, Roles.Vendeur })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            async Task AjouterCompte(string email, string nom, string motDePasse, string role)
            {
                if (await userManager.FindByEmailAsync(email) != null) return;

                var user = new ApplicationUser { UserName = email, Email = email, Nom = nom, EmailConfirmed = true };
                var resultat = await userManager.CreateAsync(user, motDePasse);
                if (resultat.Succeeded)
                    await userManager.AddToRoleAsync(user, role);
            }

            var mdpGerant = config["Seed:MotDePasseGerant"]!;
            var mdpVendeur = config["Seed:MotDePasseVendeur"]!;
            await AjouterCompte("gerant1@parapharmacie.ma", "Gérant 1", mdpGerant, Roles.Gerant);
            await AjouterCompte("gerant2@parapharmacie.ma", "Gérant 2", mdpGerant, Roles.Gerant);
            await AjouterCompte("vendeur1@parapharmacie.ma", "Vendeur 1", mdpVendeur, Roles.Vendeur);
            await AjouterCompte("vendeur2@parapharmacie.ma", "Vendeur 2", mdpVendeur, Roles.Vendeur);

            if (config["Seed:DonneesDemo"] == "true" && !await metier.Categories.AnyAsync())
            {
                await AjouterDonneesDemo(metier);
            }
        }

        private static async Task AjouterDonneesDemo(ParapharmacieContext context)
        {
            var aujourdhui = DateTime.Today;
            var visage = new Categorie { Nom = "Soins du visage", Description = "Crèmes, sérums et nettoyants" };
            var solaire = new Categorie { Nom = "Protection solaire" };
            var bebe = new Categorie { Nom = "Bébé et maman" };
            var complements = new Categorie { Nom = "Compléments alimentaires" };
            var hygiene = new Categorie { Nom = "Hygiène" };

            Produit P(string reference, string nom, Categorie c, decimal achat, decimal vente,
                      int stock, int seuil, int remise = 0, int joursPeremption = 540) => new Produit
            {
                Reference = reference, Nom = nom, Categorie = c, PrixAchat = achat, PrixVente = vente,
                QuantiteStock = stock, SeuilAlerte = seuil, Remise = remise,
                DatePeremption = aujourdhui.AddDays(joursPeremption)
            };

            var produits = new List<Produit>
            {
                P("VIS-001", "Crème hydratante 50 ml", visage, 70m, 115m, 40, 10),
                P("VIS-002", "Sérum vitamine C 30 ml", visage, 120m, 199m, 18, 5, 10),
                P("VIS-003", "Gel nettoyant 200 ml", visage, 55m, 89m, 4, 8),
                P("SOL-001", "Écran solaire SPF50+", solaire, 95m, 159m, 25, 8, 15),
                P("SOL-002", "Lait après-soleil", solaire, 48m, 79m, 12, 5, 0, 60),
                P("BEB-001", "Lait de toilette bébé", bebe, 42m, 69m, 30, 10),
                P("BEB-002", "Crème pour le change", bebe, 35m, 58m, 3, 6),
                P("COM-001", "Magnésium B6 (60 comprimés)", complements, 45m, 78m, 50, 12),
                P("COM-002", "Vitamine D3 gouttes", complements, 38m, 65m, 22, 8),
                P("HYG-001", "Dentifrice sensitive", hygiene, 22m, 36m, 60, 15),
                P("HYG-002", "Gel hydroalcoolique 500 ml", hygiene, 18m, 32m, 0, 10)
            };
            context.Produits.AddRange(produits);
            foreach (var p in produits.Where(p => p.QuantiteStock > 0))
            {
                context.MouvementsStock.Add(new MouvementStock
                {
                    Produit = p, Type = TypeMouvement.Entree, Quantite = p.QuantiteStock,
                    Motif = "Stock initial", Date = DateTime.Now.AddDays(-30)
                });
            }

            var clients = new List<Client>
            {
                new Client { Nom = "Alaoui", Prenom = "Salma", Telephone = "0600000001", Email = "salma@example.com", Ville = "Casablanca", PointsFidelite = 320 },
                new Client { Nom = "Bennani", Prenom = "Youssef", Telephone = "0600000002", Ville = "Rabat", PointsFidelite = 140 },
                new Client { Nom = "Chraibi", Prenom = "Imane", Telephone = "0600000003", Ville = "Marrakech", PointsFidelite = 20 }
            };
            context.Clients.AddRange(clients);

            context.Offres.Add(new Offre
            {
                Titre = "Offre clients réguliers", Description = "Réservée aux clients de 100 points et plus",
                Pourcentage = 4, PointsMinimum = 100,
                DateDebut = aujourdhui.AddDays(-10), DateFin = aujourdhui.AddMonths(3)
            });

            var labo = new Fournisseur { Nom = "Atlas Distribution", Telephone = "0522000000", Email = "contact@atlas.example", Ville = "Casablanca" };
            var sante = new Fournisseur { Nom = "Rif Santé", Telephone = "0537000000", Ville = "Rabat" };
            context.Fournisseurs.AddRange(labo, sante);

            // Quelques ventes déjà validées pour alimenter l'historique
            for (var i = 0; i < 4; i++)
            {
                var client = clients[i % clients.Count];
                var vente = new Vente
                {
                    Client = client, Vendeur = "vendeur1@parapharmacie.ma",
                    DateVente = DateTime.Now.AddDays(-i), Statut = StatutVente.Validee,
                    RemiseFidelite = client.RemiseNiveau
                };
                foreach (var p in new[] { produits[i], produits[i + 5] })
                {
                    vente.Lignes.Add(new LigneVente { Produit = p, Quantite = 2, PrixUnitaire = p.PrixVente, RemisePourcentage = p.Remise });
                }
                vente.CalculerTotaux();
                vente.PointsGagnes = (int)(vente.TotalNet / 10);
                context.Ventes.Add(vente);
            }

            var commande = new CommandeFournisseur { Fournisseur = labo, Statut = StatutCommande.Envoyee, DateCommande = DateTime.Now.AddDays(-2) };
            commande.Lignes.Add(new LigneCommande { Produit = produits[2], Quantite = 20, PrixAchat = produits[2].PrixAchat });
            commande.Lignes.Add(new LigneCommande { Produit = produits[10], Quantite = 30, PrixAchat = produits[10].PrixAchat });
            context.CommandesFournisseurs.Add(commande);

            await context.SaveChangesAsync();
        }
    }
}
