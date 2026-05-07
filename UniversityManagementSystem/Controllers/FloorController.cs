using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class FloorController:BaseController
    {
    private readonly FloorServices _services;

        public FloorController(FloorServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllFloors()
        {
            return new JsonResult(new { success = true, data = _services.GetAllFloor(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] FloorRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddFloor(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] FloorRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.RemoveFloor(request.Id), message = "Deleted Successfully" });
        }
    }
}
