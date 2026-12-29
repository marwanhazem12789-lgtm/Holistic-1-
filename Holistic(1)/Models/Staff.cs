using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Holistic_1_.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }
        public Department Department { get; set; }
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }

        public ICollection<Guest_Staff> Guest_Staffs { get; set; } = new List<Guest_Staff>();

    }
}
