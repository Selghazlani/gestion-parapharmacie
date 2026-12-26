using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Parapharmacie.Web.Areas.Identity.Data
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;
    }
}
