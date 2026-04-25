using CanteenSystem.Models;

namespace CanteenSystem.ViewModels
{
    public class OrderVM
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalPrice { get; set;  }
        public int FoodItemId { get; set; }
        public int StaffId { get; set; }
        public int UserId { get; set; }
        public List<FoodItem> FoodItems { get; set; } 
        public List<User> Users { get; set; }
        public List<Staff> Staffs { get; set; }     
    }
}
