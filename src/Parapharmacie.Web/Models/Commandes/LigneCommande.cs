using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parapharmacie.Web.Models
{
    public class LigneCommande
    {
        public int Id { get; set; }

        public int CommandeFournisseurId { get; set; }
        public CommandeFournisseur? CommandeFournisseur { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        [Display(Name = "Quantité commandée")]
        public int Quantite { get; set; }

        [Display(Name = "Quantité reçue")]
        public int QuantiteRecue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrixAchat { get; set; }
    }
}
