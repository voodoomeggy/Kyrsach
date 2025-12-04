using Kursovaia.Entity;
using Kursovaia.Data.Interfaces;
using Kursovaia.Services.DTO;
using Kursovaia.Services.Interfaces;

namespace Kursovaia.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool Register(string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            if (_userRepository.GetByUsername(username) != null)
            {
                return false;
            }

            if (!email.Contains('@'))
            {
                return false;
            }

            var user = new User
            {
                Username = username,
                Password = password,
                Email = email,
                Balance = 0
            };

            _userRepository.Add(user);
            return _userRepository.SaveChanges();
        }

        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = _userRepository.GetByUsername(username);
            if (user != null && user.Password == password)
            {
                return user;
            }

            return null;
        }

        public bool TopUpBalance(int userId, decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            var user = _userRepository.GetById(userId);
            if (user == null)
            {
                return false;
            }

            user.Balance += amount;
            _userRepository.Update(user);
            return _userRepository.SaveChanges();
        }

        public User? GetCurrentUser(int userId)
        {
            return _userRepository.GetById(userId);
        }
    }
}