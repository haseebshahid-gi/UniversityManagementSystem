using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class SemesterController:BaseController
    {
        private readonly SemesterServices _services;
        public SemesterController(SemesterServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllSemester()
        {
            return new JsonResult(new { success = true, data = _services.GetAllSemester(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] SemesterRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddSemester(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] SemesterRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveSemester(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
