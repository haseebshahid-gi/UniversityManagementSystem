using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class DepartmentController : BaseController
    {
        private readonly DepartmentServices _services;

        public DepartmentController(DepartmentServices services)
        {
            _services = services;
        }

        [HttpGet]
        public ActionResult GetAllDepartments()
        {
            return new JsonResult(new
            {
                success = true,
                data = _services.GetAllDepartment(),
                message = "Retrieved all departments successfully"
            });
        }

        [HttpPost]
        public ActionResult Post([FromForm] DepartmentRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _services.AddDepartment(request),
                message = "Department created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] DepartmentRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _services.RemoveDepartment(request.Id),
                message = "Department deleted successfully"
            });
        }
    }
}
