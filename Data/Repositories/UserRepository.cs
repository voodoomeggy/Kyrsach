using System.Text.Json;
using Kursovaia.Entity;
using Kursovaia.Data.Interfaces;

namespace Kursovaia.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _filePath;
        private List<User> _users;

        public UserRepository()
        {
            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Database");
            Directory.CreateDirectory(dataDirectory);
            _filePath = Path.Combine(dataDirectory, "users.json");
            _users = LoadUsers();
        }

        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public User? GetByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public List<User> GetAll()
        {
            return _users.ToList();
        }

        public void Add(User user)
        {
            if (user.Id == 0)
            {
                user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
            }
            _users.Add(user);
        }

        public void Update(User user)
        {
            var existingUser = GetById(user.Id);
            if (existingUser != null)
            {
                var index = _users.IndexOf(existingUser);
                _users[index] = user;
            }
        }

        public bool SaveChanges()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_users, options);
                File.WriteAllText(_filePath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private List<User> LoadUsers()
        {
            if (!File.Exists(_filePath))
            {
                return new List<User>();
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<User>();
                }
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }
    }
}
