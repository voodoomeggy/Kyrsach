using Microsoft.AspNetCore.Mvc;
using Kursovaia.Entity;
using Kursovaia.Services.Interfaces;
using Kursovaia.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Shop
{
    public class BuyModel : PageModel
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IProductService _productService;
        private readonly IUserService _userService;

        public BuyModel(
            IPurchaseService purchaseService,
            IProductService productService,
            IUserService userService)
        {
            _purchaseService = purchaseService;
            _productService = productService;
            _userService = userService;
        }

        [BindProperty(SupportsGet = true)]
        public int ProductId { get; set; }

        [BindProperty]
        public int Quantity { get; set; } = 1;

        public Product? Product { get; set; }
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

            Product = _productService.GetProductById(ProductId);
            CurrentUser = _userService.GetCurrentUser(userId.Value);

            if (Product == null)
            {
                return Page();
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

            Product = _productService.GetProductById(ProductId);
            CurrentUser = _userService.GetCurrentUser(userId.Value);

            if (Product == null || CurrentUser == null)
            {
                ErrorMessage = "Помилка завантаження даних";
                return Page();
            }

            if (Quantity <= 0)
            {
                ErrorMessage = "Кількість повинна бути більше 0";
                return Page();
            }

            if (Quantity > Product.Stock)
            {
                ErrorMessage = "Недостатньо товару на складі";
                return Page();
            }

            var totalPrice = Product.Price * Quantity;
            if (CurrentUser.Balance < totalPrice)
            {
                ErrorMessage = "Недостатньо коштів на балансі";
                return Page();
            }

            var success = _purchaseService.MakePurchase(userId.Value, ProductId, Quantity);
            if (success)
            {
                SuccessMessage = "Покупка успішна!";
                // Оновити дані
                Product = _productService.GetProductById(ProductId);
                CurrentUser = _userService.GetCurrentUser(userId.Value);
                return Page();
            }
            else
            {
                ErrorMessage = "Помилка при виконанні покупки";
                return Page();
            }
        }
    }
}

