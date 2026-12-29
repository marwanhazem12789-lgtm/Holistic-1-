using Holistic_1_.DTOs.StaffDTOs;
using Holistic_1_.Genarics;
using Holistic_1_.Models;

namespace Holistic_1_.AllCustoms.StaffCustom
{
    public interface IStaffRepo : IGenaricRepo<Staff>
    {
        Task<GetByName> GetByDepatmentName(int id);
    }
}
