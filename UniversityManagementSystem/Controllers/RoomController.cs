using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class RoomController:BaseController
    {
        private readonly RoomServices _services;
        public RoomController(RoomServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllRoom()
        {
            return new JsonResult(new { success = true, data = _services.GetAllRoom(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] RoomRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddRoom(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] RoomRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveRoom(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
