
using Microsoft.AspNetCore.Mvc;
using Kursovaia.Services.Interfaces;
using Kursovaia.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IUserService _userService;

        public LoginModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введіть ім'я користувача та пароль";
                return Page();
            }

            var user = _userService.Login(Username, Password);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                return RedirectToPage("/Shop/Products");
            }
            else
            {
                ErrorMessage = "Невірне ім'я користувача або пароль";
                return Page();
            }
        }
    }
}