using UserApi.Models;

namespace UserApi.Data
{
    public static class UserStore
    {
        private static readonly List<User> _users = new()
        {
            new User { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 22 },
            new User { Id = 2, Name = "Bob", Email = "bob@example.com", Age = 28 }
        };

        private static int _nextId = 3;

        public static List<User> GetAll() => _users;

        public static User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

        public static User Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
            return user;
        }

        public static bool Update(int id, User updated)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Name = updated.Name;
            existing.Email = updated.Email;
            existing.Age = updated.Age;
            return true;
        }

        public static bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            _users.Remove(existing);
            return true;
        }

        public static bool EmailExists(string email, int? excludeId = null)
        {
            return _users.Any(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                (excludeId == null || u.Id != excludeId));
        }
    }
}
