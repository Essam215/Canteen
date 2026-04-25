using CanteenSystem.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CanteenSystem.ViewModels
{
    public class StaffVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Status { get; set; }= string.Empty;
        [NotMapped]
        public int CreatedByUserId { get; set; }
        public List<User> users { get; set; } = new List<User>();
    }
}
