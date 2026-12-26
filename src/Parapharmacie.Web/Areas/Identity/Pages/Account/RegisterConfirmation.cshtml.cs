using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Parapharmacie.Web.Areas.Identity.Pages.Account
{
    // Le lien de confirmation n'est pas affiché à l'écran : il est reçu par e-mail (atelier 7)
    [AllowAnonymous]
    public class RegisterConfirmationModel : PageModel
    {
        public string? Email { get; set; }

        public void OnGet(string? email)
        {
            Email = email;
        }
    }
}
