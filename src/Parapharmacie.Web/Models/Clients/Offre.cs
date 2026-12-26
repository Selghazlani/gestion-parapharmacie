using System.ComponentModel.DataAnnotations;

namespace Parapharmacie.Web.Models
{
    // Offre personnalisée réservée aux clients ayant assez de points
    public class Offre : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(80)]
        public string Titre { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [Range(1, 50, ErrorMessage = "La remise doit être comprise entre 1 et 50 %.")]
        [Display(Name = "Remise (%)")]
        public int Pourcentage { get; set; }

        [Range(0, 100000)]
        [Display(Name = "Points minimum")]
        public int PointsMinimum { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Début")]
        public DateTime DateDebut { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Fin")]
        public DateTime DateFin { get; set; } = DateTime.Today.AddMonths(1);

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateFin < DateDebut)
            {
                yield return new ValidationResult(
                    "La date de fin doit suivre la date de début.", new[] { nameof(DateFin) });
            }
        }
    }
}
