using System.ComponentModel.DataAnnotations;

namespace Parapharmacie.Web.Models
{
    public enum TypeMouvement { Entree, Sortie, Ajustement }

    // Trace de chaque variation du stock
    public class MouvementStock
    {
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public TypeMouvement Type { get; set; }

        // Positive pour une entrée, négative pour une sortie
        [Display(Name = "Quantité")]
        public int Quantite { get; set; }

        [StringLength(200)]
        public string Motif { get; set; } = string.Empty;

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}
