using Microsoft.AspNetCore.Mvc;
using Kursovaia.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Account/Login");
        }
    }
}