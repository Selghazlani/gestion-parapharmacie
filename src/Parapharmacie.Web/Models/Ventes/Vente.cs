using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parapharmacie.Web.Models
{
    public enum StatutVente { Brouillon, Validee, Annulee }

    public class Vente
    {
        public int Id { get; set; }

        [Display(Name = "Date")]
        public DateTime DateVente { get; set; } = DateTime.Now;

        public StatutVente Statut { get; set; } = StatutVente.Brouillon;

        [StringLength(256)]
        public string Vendeur { get; set; } = string.Empty;

        [Display(Name = "Client")]
        public int? ClientId { get; set; }
        public Client? Client { get; set; }

        [Display(Name = "Remise fidélité (%)")]
        public int RemiseFidelite { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalBrut { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalRemise { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalNet { get; set; }

        // Points de fidélité attribués par cette vente
        public int PointsGagnes { get; set; }

        public ICollection<LigneVente> Lignes { get; set; } = new List<LigneVente>();

        public string NumeroFacture => $"FAC-{DateVente.Year}-{Id:D5}";

        // Calcule les totaux à partir des lignes et de la remise fidélité
        public void CalculerTotaux()
        {
            TotalBrut = Lignes.Sum(l => l.Quantite * l.PrixUnitaire);
            var apresRemiseProduits = Lignes.Sum(l => l.Montant);
            TotalNet = Math.Round(apresRemiseProduits * (100 - RemiseFidelite) / 100m, 2);
            TotalRemise = TotalBrut - TotalNet;
        }
    }
}
