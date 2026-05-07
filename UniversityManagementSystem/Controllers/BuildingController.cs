using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class BuildingController : BaseController
    {
        private readonly BuildingServices _buildingServices;
        public BuildingController(BuildingServices buildingServices)
        {
            _buildingServices = buildingServices;
        }
        [HttpGet]
        public ActionResult GetBuilding()
        {
            return new JsonResult ( new {success = true, data = _buildingServices.GetAllBuilding(), message ="Searched Successfully"});
        }
        [HttpPost]
        public ActionResult Post([FromForm] BuildingRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _buildingServices.AddBuilding(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] BuildingRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _buildingServices.RemoveBuilding(request.Id), message = "Deleted Successfully" });
        }
    }
}
