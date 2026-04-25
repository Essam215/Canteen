using CanteenSystem.Models;

namespace CanteenSystem.ViewModels
{
    public class FoodItemVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public int CreatedByUserId { get; set; }
        public List<User> users { get; set; }
    }
}
