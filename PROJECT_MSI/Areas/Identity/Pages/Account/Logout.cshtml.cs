using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Areas.Identity.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> OnGet()
        {
            // Get user info before signing out
            var user = await _userManager.GetUserAsync(User);
            var displayName = user?.FullName ?? user?.UserName ?? "User";
            var logoutMessage = $"Tạm biệt, {displayName}!";
            
            await _signInManager.SignOutAsync();
            
            // Set logout message
            TempData["LogoutMessage"] = logoutMessage;
            HttpContext.Session.SetString("LogoutMessage", logoutMessage);
            
            return Redirect("/");
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            // Get user info before signing out
            var user = await _userManager.GetUserAsync(User);
            var displayName = user?.FullName ?? user?.UserName ?? "User";
            var logoutMessage = $"Tạm biệt, {displayName}!";
            
            await _signInManager.SignOutAsync();
            
            // Set logout message
            TempData["LogoutMessage"] = logoutMessage;
            HttpContext.Session.SetString("LogoutMessage", logoutMessage);
            
            if (returnUrl != null)
            {
                return Redirect(returnUrl);
            }
            else
            {
                return Redirect("/");
            }
        }
    }
}
