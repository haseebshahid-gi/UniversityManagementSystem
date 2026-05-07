using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class DegreeLevelController:BaseController
    {
        private readonly DegreeLevelServices _services;
        public DegreeLevelController(DegreeLevelServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllDegreeLevel()
        {
            return new JsonResult(new { success = true, data = _services.GetAllDegreeLevel(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] DegreeLevelRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddDegreeLevel(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] DegreeLevelRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveDegreeLevel(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
