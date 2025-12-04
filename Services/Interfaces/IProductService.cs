using Kursovaia.Entity;
using Kursovaia.Services.DTO;
namespace Kursovaia.Services.Interfaces
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        Product? GetProductById(int id);
        bool IsAvailable(int productId, int quantity);
    }
}
