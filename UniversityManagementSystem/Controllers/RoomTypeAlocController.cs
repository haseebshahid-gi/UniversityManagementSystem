using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class RoomTypeAlocController:BaseController
    {
        private readonly RoomTypeAlocServices _services;
        public RoomTypeAlocController(RoomTypeAlocServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllRoomTypeAloc()
        {
            return new JsonResult(new { success = true, data = _services.GetAllRoomTypeAloc(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] RoomTypeAlocRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddRoomTypeAloc(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] RoomTypeAlocRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveRoomTypeAloc(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
