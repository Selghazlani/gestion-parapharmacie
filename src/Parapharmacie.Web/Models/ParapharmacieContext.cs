using Microsoft.EntityFrameworkCore;

namespace Parapharmacie.Web.Models
{
    // DbContext métier : fait le lien entre les classes C# et la base de données
    public class ParapharmacieContext : DbContext
    {
        public ParapharmacieContext(DbContextOptions<ParapharmacieContext> options)
            : base(options)
        {
        }

        // Module 1 : stocks
        public DbSet<Categorie> Categories { get; set; } = null!;
        public DbSet<Produit> Produits { get; set; } = null!;
        public DbSet<MouvementStock> MouvementsStock { get; set; } = null!;

        // Module 2 : ventes
        public DbSet<Vente> Ventes { get; set; } = null!;
        public DbSet<LigneVente> LignesVente { get; set; } = null!;

        // Module 3 : clients
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Offre> Offres { get; set; } = null!;

        // Module 4 : commandes fournisseurs
        public DbSet<Fournisseur> Fournisseurs { get; set; } = null!;
        public DbSet<CommandeFournisseur> CommandesFournisseurs { get; set; } = null!;
        public DbSet<LigneCommande> LignesCommande { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produit>().HasIndex(p => p.Reference).IsUnique();
            modelBuilder.Entity<Categorie>().HasIndex(c => c.Nom).IsUnique();

            // On interdit la suppression en cascade pour conserver l'historique
            modelBuilder.Entity<Produit>()
                .HasOne(p => p.Categorie).WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LigneVente>()
                .HasOne(l => l.Produit).WithMany()
                .HasForeignKey(l => l.ProduitId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vente>()
                .HasOne(v => v.Client).WithMany(c => c.Ventes)
                .HasForeignKey(v => v.ClientId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CommandeFournisseur>()
                .HasOne(c => c.Fournisseur).WithMany(f => f.Commandes)
                .HasForeignKey(c => c.FournisseurId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LigneCommande>()
                .HasOne(l => l.Produit).WithMany()
                .HasForeignKey(l => l.ProduitId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
