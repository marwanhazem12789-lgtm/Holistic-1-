using System.ComponentModel.DataAnnotations;

namespace Holistic_1_.DTOs.DepartmentDTOs
{
    public class AddDepartment
    {
      
        [Required, MaxLength(50)]
        public string Name { get; set; }

        public string? Descrription { get; set; }
    }
}
