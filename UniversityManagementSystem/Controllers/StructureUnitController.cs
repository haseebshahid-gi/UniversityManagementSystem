using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class StructureUnitController:BaseController
    {
        private readonly StructureUnitServices _services;
        public StructureUnitController(StructureUnitServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllStructureUnit()
        {
            return new JsonResult(new { success = true, data = _services.GetAllStructureUnit(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] StructureUnitRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddStructureUnit(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] StructureUnitRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveStructureUnit(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
