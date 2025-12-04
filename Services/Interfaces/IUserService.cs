using Kursovaia.Entity;
using Kursovaia.Services.DTO;
namespace Kursovaia.Services.Interfaces
{
    public interface IUserService
    {
        bool Register(string username, string password, string email);
        User? Login(string username, string password);
        bool TopUpBalance(int userId, decimal amount);
        User? GetCurrentUser(int userId);
    }
}
