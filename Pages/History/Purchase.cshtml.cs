using Microsoft.AspNetCore.Mvc;
using Kursovaia.Services.DTO;
using Kursovaia.Services.Interfaces;
using Kursovaia.Helpers;
using Kursovaia.Entity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Account
{
    public class History : PageModelHelper
    {
        public class PurchasesModel : PageModel
        {
            private readonly IPurchaseService _purchaseService;
            private readonly IProductService _productService;
            private readonly IUserService _userService;

            public PurchasesModel(
                IPurchaseService purchaseService,
                IProductService productService,
                IUserService userService)
            {
                _purchaseService = purchaseService;
                _productService = productService;
                _userService = userService;
            }

            public List<Purchase> Purchases { get; set; } = new();
            public User? CurrentUser { get; set; }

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

                Purchases = _purchaseService.GetUserPurchaseHistory(userId.Value);
                return Page();
            }

            public string GetProductName(int productId)
            {
                var product = _productService.GetProductById(productId);
                return product?.Name ?? "Невідомий товар";
            }
        }
    }
}