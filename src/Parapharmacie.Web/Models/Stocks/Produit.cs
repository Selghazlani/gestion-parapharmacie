using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parapharmacie.Web.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La référence est obligatoire.")]
        [StringLength(30)]
        [Display(Name = "Référence")]
        public string Reference { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 100000, ErrorMessage = "Le prix doit être positif.")]
        [Display(Name = "Prix d'achat (DH)")]
        public decimal PrixAchat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 100000, ErrorMessage = "Le prix doit être positif.")]
        [Display(Name = "Prix de vente (DH)")]
        public decimal PrixVente { get; set; }

        [Range(0, 100000)]
        [Display(Name = "Quantité en stock")]
        public int QuantiteStock { get; set; }

        [Range(0, 10000)]
        [Display(Name = "Seuil d'alerte")]
        public int SeuilAlerte { get; set; } = 5;

        [Range(0, 90, ErrorMessage = "La remise doit être comprise entre 0 et 90 %.")]
        [Display(Name = "Remise (%)")]
        public int Remise { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de péremption")]
        public DateTime? DatePeremption { get; set; }

        [Display(Name = "Catégorie")]
        public int CategorieId { get; set; }

        [Display(Name = "Catégorie")]
        public Categorie? Categorie { get; set; }

        // Propriété calculée (non stockée en base)
        public bool StockFaible => QuantiteStock <= SeuilAlerte;
    }
}
