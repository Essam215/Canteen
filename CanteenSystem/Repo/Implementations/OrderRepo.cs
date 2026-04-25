using CanteenSystem.Context;
using CanteenSystem.Models;
using CanteenSystem.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CanteenSystem.Repo.Implementations
{
    public class OrderRepo : IGenericRepo<Order>
    {
        private readonly MyDbContext _context;

        public OrderRepo(MyDbContext context)
        {
            _context = context;
        }
        public void Add(Order item)
        {
            _context.Orders.Add(item);
        }

        public void Delete(Order item)
        {
            _context.Orders.Remove(item);
        }

        public List<Order> GetAll()
        {
            return _context.Orders.Include(s => s.FoodItem).Include(s => s.User).Include(s => s.Staff).ToList();
        }

        public Order GetById(int id)
        {
            return _context.Orders.Include(s => s.FoodItem).Include(s => s.User).Include(s => s.Staff).FirstOrDefault(s => s.OrderId == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Order item)
        {
            _context.Orders.Update(item);
        }
    }
}
