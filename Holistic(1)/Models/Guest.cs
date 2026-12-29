using System.ComponentModel.DataAnnotations;

namespace Holistic_1_.Models
{
    public class Guest
    {
        [Key]
        public int Id {  get; set; }
        [Required , MaxLength(50)]
        public string Name { get; set; }
        [Required , EmailAddress]
        public string Email { get; set; }
        public Room? Room { get; set; }
        public int? RoomId { get; set; }
        public ICollection<Guest_Staff> Guest_Staffs { get; set; } = new List<Guest_Staff>();

    }
}
