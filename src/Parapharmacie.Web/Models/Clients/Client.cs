using System.ComponentModel.DataAnnotations;

namespace Parapharmacie.Web.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(60)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(60)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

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

        [Display(Name = "Inscrit le")]
        public DateTime DateInscription { get; set; } = DateTime.Now;

        [Display(Name = "Points de fidélité")]
        public int PointsFidelite { get; set; }

        public ICollection<Vente> Ventes { get; set; } = new List<Vente>();

        public string NomComplet => $"{Prenom} {Nom}";

        // Programme de fidélité : 1 point par tranche de 10 DH
        public string Niveau => PointsFidelite >= 300 ? "Or" : PointsFidelite >= 100 ? "Argent" : "Bronze";

        public int RemiseNiveau => PointsFidelite >= 300 ? 5 : PointsFidelite >= 100 ? 3 : 0;
    }
}
