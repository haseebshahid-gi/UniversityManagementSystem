using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class RoomFeatureController:BaseController
    {
        private readonly RoomFeatureServices _services;
        public RoomFeatureController(RoomFeatureServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllRoomFeature()
        {
            return new JsonResult(new { success = true, data = _services.GetAllRoomFeature(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] RoomFeatureRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddRoomFeature(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] RoomFeatureRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveRoomFeature(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
