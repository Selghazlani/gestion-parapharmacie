using System.ComponentModel.DataAnnotations;

namespace Parapharmacie.Web.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(60)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Description { get; set; }

        public ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}
