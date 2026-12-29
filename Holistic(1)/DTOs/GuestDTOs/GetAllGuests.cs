using Holistic_1_.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Holistic_1_.DTOs.GuestDTOs
{
    public class GetAllGuests
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public GetRooms? Room { get; set; }
        public List<GetStaff> Saff { get; set; }
        
    }
    public class GetRooms
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required, MaxLength(50)]
        public string Type { get; set; }
        
    }
    public class GetStaff
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }
       
       
    }
}
