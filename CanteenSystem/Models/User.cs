using System.ComponentModel.DataAnnotations;

namespace CanteenSystem.Models
{
    public class User
    {
        [Key]
        public int UsedId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [StringLength(11, ErrorMessage = " more than 8 characters")]
        public string Password { get; set; } = string.Empty;
        [Required, StringLength(11)]
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        //relations 
        public List<Staff> Staffs { get; set; } = new List<Staff>();
        public List<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}