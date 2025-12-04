using Kursovaia.Data.Interfaces;
using Kursovaia.Entity;
using Kursovaia.Services.DTO;
using Kursovaia.Services.Interfaces;

namespace Kursovaia.Services.Implementations
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;

        public PurchaseService(
            IPurchaseRepository purchaseRepository,
            IProductRepository productRepository,
            IUserRepository userRepository)
        {
            _purchaseRepository = purchaseRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public bool MakePurchase(int userId, int productId, int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }

            var user = _userRepository.GetById(userId);
            var product = _productRepository.GetById(productId);

            if (user == null || product == null)
            {
                return false;
            }

            if (product.Stock < quantity)
            {
                return false;
            }

            var totalPrice = product.Price * quantity;
            if (user.Balance < totalPrice)
            {
                return false;
            }

            user.Balance -= totalPrice;
            product.DecreaseStock(quantity);

            var purchase = new Purchase
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity,
                TotalPrice = totalPrice,
                PurchaseDate = DateTime.Now
            };

            _purchaseRepository.Add(purchase);
            _userRepository.Update(user);
            _productRepository.Update(product);

            return _purchaseRepository.SaveChanges() &&
                   _userRepository.SaveChanges() &&
                   _productRepository.SaveChanges();
        }

        public List<Purchase> GetUserPurchaseHistory(int userId)
        {
            return _purchaseRepository.GetByUserId(userId);
        }
        }
    }
