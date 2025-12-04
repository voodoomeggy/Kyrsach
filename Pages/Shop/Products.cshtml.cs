using Microsoft.AspNetCore.Mvc;
using Kursovaia.Entity;
using Kursovaia.Services.Interfaces;
using Kursovaia.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kursovaia.Pages.Shop
{
    public class ProductsModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IUserService _userService;

        public ProductsModel(IProductService productService, IUserService userService)
        {
            _productService = productService;
            _userService = userService;
        }

        public List<Product> Products { get; set; } = new();
        public User? CurrentUser { get; set; }

        public void OnGet()
        {
            Products = _productService.GetAllProducts();

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                CurrentUser = _userService.GetCurrentUser(userId.Value);
            }
        }

        public IActionResult OnPostBuy(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            return RedirectToPage("/Shop/Buy", new { productId = productId });
        }
    }
}
