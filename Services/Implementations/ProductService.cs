using Kursovaia.Entity;
using Kursovaia.Data.Interfaces;
using Kursovaia.Services.Interfaces;

namespace Kursovaia.Services.Implementations
{
        public class ProductService : IProductService
        {
            private readonly IProductRepository _productRepository;

            public ProductService(IProductRepository productRepository)
            {
                _productRepository = productRepository;
            }

            public List<Product> GetAllProducts()
            {
                return _productRepository.GetAll();
            }

            public Product? GetProductById(int id)
            {
                return _productRepository.GetById(id);
            }

            public bool IsAvailable(int productId, int quantity)
            {
                var product = _productRepository.GetById(productId);
                return product != null && product.Stock >= quantity && quantity > 0;
            }
        }


    }

