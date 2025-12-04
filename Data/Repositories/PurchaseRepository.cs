using System.Text.Json;
using Kursovaia.Entity;
using Kursovaia.Data.Interfaces;

namespace Kursovaia.Data.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly string _filePath;
        private List<Purchase> _purchases;

        public PurchaseRepository()
        {
            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Database");
            Directory.CreateDirectory(dataDirectory);
            _filePath = Path.Combine(dataDirectory, "purchases.json");
            _purchases = LoadPurchases();
        }

        public List<Purchase> GetByUserId(int userId)
        {
            return _purchases.Where(p => p.UserId == userId).ToList();
        }

        public void Add(Purchase purchase)
        {
            if (purchase.Id == 0)
            {
                purchase.Id = _purchases.Count > 0 ? _purchases.Max(p => p.Id) + 1 : 1;
            }
            _purchases.Add(purchase);
        }

        public List<Purchase> GetAll()
        {
            return _purchases.ToList();
        }

        public bool SaveChanges()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_purchases, options);
                File.WriteAllText(_filePath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private List<Purchase> LoadPurchases()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Purchase>();
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Purchase>();
                }
                return JsonSerializer.Deserialize<List<Purchase>>(json) ?? new List<Purchase>();
            }
            catch
            {
                return new List<Purchase>();
            }
        }
    }
}
