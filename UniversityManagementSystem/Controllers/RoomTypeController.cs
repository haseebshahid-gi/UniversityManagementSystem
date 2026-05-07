using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class RoomTypeController:BaseController
    {
        private readonly RoomTypeServices _services;
        public RoomTypeController(RoomTypeServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllRoomType()
        {
            return new JsonResult(new { success = true, data = _services.GetAllRoomType(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] RoomTypeRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddRoomType(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] RoomTypeRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveRoomType(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
