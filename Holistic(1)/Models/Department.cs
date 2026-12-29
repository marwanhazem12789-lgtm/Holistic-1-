using System.ComponentModel.DataAnnotations;

namespace Holistic_1_.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
      
        public string? Descrription { get; set; }
        public ICollection<Staff> Staffs { get; set; } = new List<Staff>();
    }
}
