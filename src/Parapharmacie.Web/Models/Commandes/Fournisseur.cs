using System.ComponentModel.DataAnnotations;

namespace Parapharmacie.Web.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [StringLength(100)]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Adresse { get; set; }

        [StringLength(60)]
        public string? Ville { get; set; }

        public ICollection<CommandeFournisseur> Commandes { get; set; } = new List<CommandeFournisseur>();
    }
}
