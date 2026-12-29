using Holistic_1_.DTOs.GuestDTOs;
using Holistic_1_.Genarics;
using Holistic_1_.Models;
using Microsoft.EntityFrameworkCore;

namespace Holistic_1_.AllCustoms.GuestCustom
{
    public class GuestRepo : GenaricRepo<Guest>, IGuestRepo
    {
        private readonly Context _context;
        public GuestRepo(Context context) : base(context)
        {
            _context = context;
        }
       

      public async  Task<List<GetAllGuests>> GetAllWithInfo()
        {
            return await _context.Guests.Include(o => o.Guest_Staffs).ThenInclude(p => p.Staff).Include(i => i.Room).Select(l => new GetAllGuests
            {
                Name = l.Name,
                Email = l.Email,
                Id = l.Id,
                Room = new GetRooms
                {
                    Id = l.Room.Id,
                    RoomNumber = l.Room.RoomNumber,
                    Type = l.Room.Type
                },
                Saff = l.Guest_Staffs.Select(o => new GetStaff
                {
                    Id = o.Staff.Id,
                    Name = o.Staff.Name,
                    Email = o.Staff.Email,
                    Phone = o.Staff.Phone,
                }).ToList()
            }).ToListAsync();
        }
    }
}
