using Microsoft.AspNetCore.Mvc;
using Kursovaia.Services.Interfaces;
using Kursovaia.Helpers;
using Kursovaia.Entity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Account
{
    public class BalanceModel : PageModel
    {
        private readonly IUserService _userService;

        public BalanceModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public decimal Amount { get; set; }

        public User? CurrentUser { get; set; }
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public IActionResult OnGet()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            CurrentUser = _userService.GetCurrentUser(userId.Value);
            if (CurrentUser == null)
            {
                return RedirectToPage("/Account/Login");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            CurrentUser = _userService.GetCurrentUser(userId.Value);
            if (CurrentUser == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (Amount <= 0)
            {
                ErrorMessage = "Сума повинна бути більше 0";
                return Page();
            }

            var success = _userService.TopUpBalance(userId.Value, Amount);
            if (success)
            {
                SuccessMessage = $"Баланс успішно поповнено на {Amount.ToString("C")}";
                CurrentUser = _userService.GetCurrentUser(userId.Value);
                Amount = 0;
            }
            else
            {
                ErrorMessage = "Помилка при поповненні балансу";
            }

            return Page();
        }
    }
}