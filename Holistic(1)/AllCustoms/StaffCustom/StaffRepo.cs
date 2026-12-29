using Holistic_1_.DTOs.StaffDTOs;
using Holistic_1_.Genarics;
using Holistic_1_.Models;
using Microsoft.EntityFrameworkCore;

namespace Holistic_1_.AllCustoms.StaffCustom
{
    public class StaffRepo : GenaricRepo<Staff>, IStaffRepo
    {
        private readonly Context _context;
        public StaffRepo(Context context) : base(context)
        {
            _context = context;
        }
        public async Task<GetByName> GetByDepatmentName(int id)
        {
           return await _context.Staffs.Where(s => s.DepartmentId == id)
                .Select(s => new GetByName
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    DepartmentName = s.Department.Name
                }).FirstOrDefaultAsync();
        }
    }
}
