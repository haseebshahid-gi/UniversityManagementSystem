using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class RoomFeatureAlocController:BaseController
    {
        private readonly RoomFeatureAlocServices _services;
        public RoomFeatureAlocController(RoomFeatureAlocServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllRoomFeatureAloc()
        {
            return new JsonResult(new { success = true, data = _services.GetAllRoomFeatureAloc(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] RoomFeatureAlocRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddRoomFeatureAloc(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] RoomFeatureAlocRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveRoomFeatureAloc(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
