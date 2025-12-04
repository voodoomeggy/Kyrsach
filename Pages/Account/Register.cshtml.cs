using Microsoft.AspNetCore.Mvc;
using Kursovaia.Services.Interfaces;
using Kursovaia.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IUserService _userService;

        public RegisterModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Всі поля обов'язкові для заповнення";
                return Page();
            }

            var success = _userService.Register(Username, Password, Email);
            if (success)
            {
                SuccessMessage = "Реєстрація успішна! Тепер ви можете увійти.";
                return Page();
            }
            else
            {
                ErrorMessage = "Помилка реєстрації. Можливо, користувач з таким ім'ям вже існує.";
                return Page();
            }
        }
    }
}