using System.ComponentModel.DataAnnotations;

namespace Holistic_1_.DTOs.GuestDTOs
{
        public class UpdateGuest
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public List<int>? StaffIds { get; set; }
            public EditInRommDto? Room { get; set; }
        }

        public class EditInRommDto
    {
            [Required]
            public string RoomNumber { get; set; }
            [Required]
            [MaxLength(50)]
            public string Type { get; set; }
        }

    
}
