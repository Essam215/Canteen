using CanteenSystem.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CanteenSystem.ViewModels
{
    public class OrderIndexVM
    {
        public int Id { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public int StaffId { get; set; }
        public  int FoodItemId { get; set; }
        public List<Staff> staffs { get; set; }
        public List<FoodItem> foodItems { get; set; }
    }
}