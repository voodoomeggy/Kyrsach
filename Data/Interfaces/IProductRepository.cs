using System;
using Kursovaia.Entity;
namespace Kursovaia.Data.Interfaces
{
    public interface IProductRepository
    {
        Product? GetById(int id);
        List<Product> GetAll();
        void Add(Product product);
        void Update(Product product);
        bool SaveChanges();
    }
}
