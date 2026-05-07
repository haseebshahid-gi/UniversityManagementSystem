using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class StructureTypeController:BaseController
    {
        private readonly StructureTypeServices _services;
        public StructureTypeController(StructureTypeServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllStructureType()
        {
            return new JsonResult(new { success = true, data = _services.GetAllStructureType(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] StructureTypeRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddStructureType(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] StructureTypeRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveStructureType(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
