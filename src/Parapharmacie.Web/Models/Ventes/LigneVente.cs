using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parapharmacie.Web.Models
{
    public class LigneVente
    {
        public int Id { get; set; }

        public int VenteId { get; set; }
        public Vente? Vente { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        [Display(Name = "Quantité")]
        public int Quantite { get; set; }

        // Prix et remise copiés du produit au moment de la vente
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixUnitaire { get; set; }

        public int RemisePourcentage { get; set; }

        public decimal Montant => Math.Round(Quantite * PrixUnitaire * (100 - RemisePourcentage) / 100m, 2);
    }
}
