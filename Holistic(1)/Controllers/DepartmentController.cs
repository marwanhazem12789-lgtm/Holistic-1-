using Holistic_1_.DTOs.DepartmentDTOs;
using Holistic_1_.Genarics;
using Holistic_1_.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Holistic_1_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenaricRepo<Department> _Departmentreepo;
        public DepartmentController(IGenaricRepo<Department> Departmentreepo)
        {
            _Departmentreepo = Departmentreepo;
        }
        [HttpPost]
        public async Task<IActionResult>AddDepartment(AddDepartment dto)
        {
            if (!ModelState.IsValid)
            {
               return  BadRequest(ModelState);
            }
            var t = new Department
            {
                Name = dto.Name,
                Descrription = dto.Descrription,
            };
            await _Departmentreepo.Add(t);
            return Created("",t);

        }
    }
}
