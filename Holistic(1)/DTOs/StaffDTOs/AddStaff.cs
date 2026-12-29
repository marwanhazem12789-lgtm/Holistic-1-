using Holistic_1_.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Holistic_1_.DTOs.StaffDTOs
{
    public class AddStaff
    {  
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
    }
}
