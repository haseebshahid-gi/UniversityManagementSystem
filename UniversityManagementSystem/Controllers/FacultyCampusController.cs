using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class FacultyCampusController:BaseController
    {
        private readonly FacultyCampusServices _services;
        public FacultyCampusController(FacultyCampusServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllFacultyCampuses()
        {
            var campuses = _services.GetAllFacultyCampus();
            return new JsonResult(new { success = true, data = campuses, message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] FacultyCampusRequestDTO request)
        {
            var campus = _services.AddFacultyCampus(request);
            return new JsonResult(new { success = true, data = campus, message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] FacultyCampusRequestDTO request)
        {
            _services.RemoveFacultyCampus(request.Id);
            return new JsonResult(new { success = true, message = "Deleted Successfully" });
        }
    }
}
