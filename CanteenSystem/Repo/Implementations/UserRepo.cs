using CanteenSystem.Context;
using CanteenSystem.Models;
using CanteenSystem.Repo.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CanteenSystem.Repo.Implementations
{
    public class UserRepo : IUserRepo
    {
        private readonly MyDbContext _context;

        public UserRepo(MyDbContext context) { _context = context; }
        public void Add(User item)
        {
            _context.Users.Add(item);
        }

        public void Delete(User item)
        {
            _context.Users.Remove(item);
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User GetById(int id)
        {
            return _context.Users.Where(u => u.UsedId == id).FirstOrDefault();
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(User item)
        {
            _context.Users.Update(item); 
        }
        public List<User> Filter(int ? id)
        {
            var quary = _context.Users.AsQueryable();

            if (id.HasValue)
            {
                quary = quary.Where(s => s.UsedId == id);
            }

            return quary.ToList();
        }

        public List<User> Search(string ? name)
        {
            var quary = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                quary = quary.Where(s => s.Name.ToLower().Contains(name.ToLower()));
            }

            return quary.ToList();
        }
    }
}
