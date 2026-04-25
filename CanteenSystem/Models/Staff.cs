using System.ComponentModel.DataAnnotations;

namespace CanteenSystem.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string JobTitle { get; set; } = string.Empty;
        [StringLength(11, ErrorMessage = "Fuck Yaaaah")]
        public string Phone { get; set; } = string.Empty;
        public string Status { get; set; } = "Available";
        public int CreatedByUserId { get; set; }

        // navigation property
        public User? User { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();

    }
}