using System.Collections.Generic;
using System.Linq;
using robot_controller_api.Models;

namespace robot_controller_api.Persistence
{
    public class UserDataAccess
    {
        private readonly RobotContext _context;
        public UserDataAccess(RobotContext context)
        {
            _context = context;
        }

        public IEnumerable<UserModel> GetAll() => _context.Users.ToList();
        public UserModel? GetById(int id) => _context.Users.FirstOrDefault(u => u.Id == id);
        public UserModel? GetByEmail(string email) => _context.Users.FirstOrDefault(u => u.Email == email);
        public IEnumerable<UserModel> GetAdmins() => _context.Users.Where(u => u.Role == "Admin").ToList();
        public void Add(UserModel user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }
        public void Update(UserModel user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var user = GetById(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
