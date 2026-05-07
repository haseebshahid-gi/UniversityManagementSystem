using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class CampusController:BaseController
    {
        private readonly CampusServices _campusServices;
        public CampusController(CampusServices campusServices)
        {
            _campusServices = campusServices;
        }
        [HttpGet]
        public ActionResult GetCampus()
        {
            return new JsonResult(new { success = true, data = _campusServices.GetAllCampus(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] CampusRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _campusServices.AddCampus(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] CampusRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _campusServices.RemoveCampus(request.Id), message = "Deleted Successfully" });
        }
    }
}
