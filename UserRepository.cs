using System.Linq;
using try3.Data;
using try3.Models;

namespace try3.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public User Login(string username, string password)
        {
            return _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}