using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class StructureDesignationController:BaseController
    {
        private readonly StructureDesignationServices _services;
        public StructureDesignationController(StructureDesignationServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllStructureDesignation()
        {
            return new JsonResult(new { success = true, data = _services.GetAllStructureDesignation(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] StructureDesignationRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddStructureDesignation(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] StructureDesignationRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveStructureDesignation(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
