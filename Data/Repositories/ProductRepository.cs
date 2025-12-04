using System.Text.Json;
using Kursovaia.Entity;
using Kursovaia.Data.Interfaces;

namespace Kursovaia.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _filePath;
        private List<Product> _products;
        private JsonSerializerOptions? _jsonOptions;

        public ProductRepository()
        {
            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Database");
            Directory.CreateDirectory(dataDirectory);
            _filePath = Path.Combine(dataDirectory, "products.json");
            _products = LoadProducts();
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetAll()
        {
            return _products.ToList();
        }

        public void Add(Product product)
        {
            if (product.Id == 0)
            {
                product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            }
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existingProduct = GetById(product.Id);
            if (existingProduct != null)
            {
                var index = _products.IndexOf(existingProduct);
                _products[index] = product;
            }
        }

        public bool SaveChanges()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_products, options);
                File.WriteAllText(_filePath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private List<Product> LoadProducts()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Product>();
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Product>();
                }
                return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
            catch
            {
                return new List<Product>();
            }
        }
        private void InitializeProducts()
        {

            if (File.Exists(_filePath) && GetAll().Any())
                return;

            var initialProducts = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Букет тюльпанів",
                    Price = 1600,
                    Stock = 3,
                },
                new Product
                {
                    Id = 2,
                    Name = "Букет лаванди з трояндами",
                    Price = 1500,
                    Stock = 2,
                },
                new Product
                {
                    Id = 3,
                    Name = "Букет гортензії з гіпсофілами",
                    Price = 2600,
                    Stock = 5,
                },
                new Product
                {
                    Id = 4,
                    Name = "Букет ромашек",
                    Price = 1000,
                    Stock = 6,
                },
                new Product
                {
                    Id = 5,
                    Name = "Букет троянд",
                    Price = 3200,
                    Stock = 7,
                },
            };

            var json = JsonSerializer.Serialize(initialProducts, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
} 
