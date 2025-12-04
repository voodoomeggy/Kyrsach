using System;
using Kursovaia.Entity;
namespace Kursovaia.Data.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(int id);
        User? GetByUsername(string username);
        List<User> GetAll();
        void Add(User user);
        void Update(User user);
        bool SaveChanges();
    }
}
