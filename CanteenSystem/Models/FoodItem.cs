using System.ComponentModel.DataAnnotations;
namespace CanteenSystem.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Range(0.1, double.MaxValue, ErrorMessage ="enter a price that is greater than 0 MF")]
        public double Price { get; set; }
        [Required]
        public string Category { get; set; } = string.Empty;
        public int CreatedByUserId { get; set; }

        //navigation property

        public User? User { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}