using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class FacultyController:BaseController
    {
        private readonly FacultyServices _services;
        public FacultyController(FacultyServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllFacultys()
        {
            return new JsonResult(new { success = true, data = _services.GetAllFaculty(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] FacultyRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddFaculty(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] FacultyRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveFaculty(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
