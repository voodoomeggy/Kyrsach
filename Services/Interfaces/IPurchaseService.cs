using Kursovaia.Entity;
using Kursovaia.Services.DTO;
namespace Kursovaia.Services.Interfaces
{
    public interface IPurchaseService
    {
        bool MakePurchase(int userId, int productId, int quantity);
        List<Purchase> GetUserPurchaseHistory(int userId);
    }
}
