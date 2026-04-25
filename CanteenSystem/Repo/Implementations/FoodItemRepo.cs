using CanteenSystem.Context;
using CanteenSystem.Models;
using CanteenSystem.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CanteenSystem.Repo.Implementations
{
    public class FoodItemRepo : IGenericRepo<FoodItem>
    {
        private readonly MyDbContext _context;

        public FoodItemRepo(MyDbContext context)
        {
            _context = context;
        }
        public void Add(FoodItem item)
        {
            _context.FoodItems.Add(item);
        }

        public void Delete(FoodItem item)
        {
            _context.FoodItems.Remove(item);
        }

        public List<FoodItem> GetAll()
        {
            return _context.FoodItems.Include(s => s.User).ToList();
        }

        public FoodItem GetById(int id)
        {
            return _context.FoodItems.Include(s => s.User).Where(s => s.FoodItemId == id).FirstOrDefault();
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(FoodItem item)
        {
            _context.FoodItems.Update(item);
        }
    }
}
