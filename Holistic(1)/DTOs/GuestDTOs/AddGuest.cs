using System.ComponentModel.DataAnnotations;

namespace Holistic_1_.DTOs.GuestDTOs
{
    public class AddGuest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(1)]
        public List<int> StaffIds { get; set; } = new();
        public RoomDto? Room { get; set; }
    }


    public class RoomDto
    {
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        [MaxLength(50)]
        public string Type { get; set; }
    }
}
