using System.ComponentModel.DataAnnotations;

namespace CanteenSystem.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public DateTime OrderDateTime { get; set; }
        [Range(0.1, int.MaxValue, ErrorMessage = "Fuck Yaahh")]
        public double TotalPrice { get; set; }
        public string Status { get; set; } = "Cooking";
        public int StaffId { get; set; }
        public int FoodItemId { get; set; }
        public int UserId { get; set; }

        //navigation property
        public User? User { get; set; }
        public Staff? Staff { get; set; }
        public FoodItem? FoodItem { get; set; }
    }
}
