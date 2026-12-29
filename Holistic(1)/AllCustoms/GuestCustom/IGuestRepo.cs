using Holistic_1_.DTOs.GuestDTOs;
using Holistic_1_.Genarics;
using Holistic_1_.Models;

namespace Holistic_1_.AllCustoms.GuestCustom
{
    public interface IGuestRepo : IGenaricRepo<Guest>
    {
        Task<List<GetAllGuests>> GetAllWithInfo();
    }
}
