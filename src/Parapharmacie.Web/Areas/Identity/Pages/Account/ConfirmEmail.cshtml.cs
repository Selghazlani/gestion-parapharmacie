using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Parapharmacie.Web.Areas.Identity.Data;

namespace Parapharmacie.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ConfirmEmailModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public string Message { get; set; } = string.Empty;
        public bool Reussi { get; set; }

        public async Task<IActionResult> OnGetAsync(string? userId, string? code)
        {
            if (userId == null || code == null) return RedirectToPage("./Login");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var jeton = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, jeton);
            Reussi = result.Succeeded;
            Message = Reussi
                ? "Merci, votre adresse e-mail est confirmée."
                : "Le lien est invalide ou a expiré.";
            return Page();
        }
    }
}
