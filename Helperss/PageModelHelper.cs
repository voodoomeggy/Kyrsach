using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Helpers
{
    public class PageModelHelper : PageModel
    {
        protected int? CurrentUserId => HttpContext.Session.GetUserId();
        protected string CurrentUsername => HttpContext.Session.GetUsername();
        protected bool IsAuthenticated => HttpContext.Session.IsAuthenticated();

        protected IActionResult CheckAuthentication()
        {
            if (!IsAuthenticated)
            {
                return RedirectToPage("/Account/Login");
            }
            return null;
        }
    }
}