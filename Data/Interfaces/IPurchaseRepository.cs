using Kursovaia.Entity;
using System;
namespace Kursovaia.Data.Interfaces
{
    public interface IPurchaseRepository
    {
        List<Purchase> GetByUserId(int userId);
        void Add(Purchase purchase);
        List<Purchase> GetAll();
        bool SaveChanges();

    }
}
