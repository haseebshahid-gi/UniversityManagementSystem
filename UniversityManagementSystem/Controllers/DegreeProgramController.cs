using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class DegreeProgramController : BaseController
    {
        private readonly DegreeProgramServices _services;

        public DegreeProgramController(DegreeProgramServices services)
        {
            _services = services;
        }

        [HttpGet]
        public ActionResult GetAllDegreePrograms()
        {
            return new JsonResult(new{success = true,data = _services.GetAllDegreeProgram(), message = "Searched Successfully"
            });
        }

        [HttpPost]
        public ActionResult Post([FromForm] DegreeProgramRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _services.AddDegreeProgram(request),
                message = "Created Successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] DegreeProgramRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _services.RemoveDegreeProgram(request.Id),
                message = "Deleted Successfully"
            });
        }
    }
}
