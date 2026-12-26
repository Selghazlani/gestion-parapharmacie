using System.ComponentModel.DataAnnotations;

namespace Parapharmacie.Web.Models
{
    public enum StatutCommande { Brouillon, Envoyee, Recue, Annulee }

    public class CommandeFournisseur
    {
        public int Id { get; set; }

        [Display(Name = "Date de commande")]
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Display(Name = "Date de réception")]
        public DateTime? DateReception { get; set; }

        public StatutCommande Statut { get; set; } = StatutCommande.Brouillon;

        [Display(Name = "Fournisseur")]
        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        public ICollection<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();

        public string Numero => $"CMD-{DateCommande.Year}-{Id:D5}";

        public decimal Total => Lignes.Sum(l => l.Quantite * l.PrixAchat);
    }
}
