
using Holistic_1_.AllCustoms.GuestCustom;
using Holistic_1_.DTOs.GuestDTOs;
using Holistic_1_.Genarics;
using Holistic_1_.Models;
using Microsoft.AspNetCore.Mvc;

namespace Holistic_1_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IGenaricRepo<Guest> GuestRepo;
        private readonly IGenaricRepo<Staff> StaffRepo;
        private readonly IGuestRepo GuestRepoCustom;

        public GuestController(
            IGenaricRepo<Guest> guestRepo,
            IGenaricRepo<Staff> staffRepo,
            IGuestRepo guestRepoCustom)
        {
            GuestRepo = guestRepo;
            StaffRepo = staffRepo;
            GuestRepoCustom = guestRepoCustom;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await GuestRepo.GetById(id);

            if (guest == null)
                return NotFound();

            GuestRepo.Delete(guest);

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGuests()
        {
            var guests = await GuestRepoCustom.GetAllWithInfo();

            return Ok(guests);
        }

        [HttpPost]
        public async Task<IActionResult> AddGuest(AddGuest dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var staffList = new List<Staff>();
            foreach (var id in dto.StaffIds.Distinct())
            {
                var staff = await StaffRepo.GetById(id);
                if (staff == null)
                {
                    return BadRequest($"Staff ID {id} not found");
                }
                staffList.Add(staff);
            }
            var newGuest = new Guest
            {
                Name = dto.Name,
                Email = dto.Email,
                Guest_Staffs = staffList.Select(s => new Guest_Staff
                {
                    StaffId = s.Id
                }).ToList()
            };
            if (dto.Room != null)
            {
                newGuest.Room = new Room
                {
                    RoomNumber = dto.Room.RoomNumber,
                    Type = dto.Room.Type
                };
            }
            await GuestRepo.Add(newGuest);
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id,UpdateGuest dto)
        {
            var guest = await GuestRepo.GetById(id);

            if (guest == null)
            {
                return NotFound();
            }

            guest.Name = dto.Name;
            guest.Email = dto.Email;

            if (dto.Room != null)
            {
                if (guest.Room == null)
                {
                    guest.Room = new Room();
                }

                guest.Room.RoomNumber = dto.Room.RoomNumber;
                guest.Room.Type = dto.Room.Type;
            }

            if (dto.StaffIds != null)
            {
                var staffList = new List<Staff>();

                foreach (var staffId in dto.StaffIds.Distinct())
                {
                    var staff = await StaffRepo.GetById(staffId);

                    if (staff == null)
                        return BadRequest();

                    staffList.Add(staff);
                }

                foreach (var staff in staffList)
                {
                    guest.Guest_Staffs.Add(new Guest_Staff
                    {
                        GuestId = guest.Id,
                        StaffId = staff.Id
                    });
                }
            }

            GuestRepo.Update(guest);

            return NoContent();
        }
    }
}
