using Holistic_1_.AllCustoms.StaffCustom;
using Holistic_1_.Genarics;
using Holistic_1_.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Holistic_1_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffRepo _Staffreepo;
        private readonly IGenaricRepo<Department> _Departmentreepo;
        public StaffController(IStaffRepo _Staffreepo, IGenaricRepo<Department> _Departmentreepo)

        {
            this._Departmentreepo = _Departmentreepo;
            this._Staffreepo = _Staffreepo;
        }
        [HttpGet("Id")]
        public async Task<IActionResult> GetStaffById(int Id)
        {
            var staff = await _Staffreepo.GetByDepatmentName(Id);
            if (staff == null)
            {
                return NotFound();
            }
            return Ok(staff);
        }
        [HttpPost]
        public async Task<IActionResult> AddSaff(DTOs.StaffDTOs.AddStaff dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var d = await _Departmentreepo.GetById(dto.DepartmentId);
            if (d == null)
            {
                return NotFound();
            }
            var t = new Staff
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                DepartmentId = dto.DepartmentId,
            };
            await _Staffreepo.Add(t);
            return Created();
        }

    }
}
