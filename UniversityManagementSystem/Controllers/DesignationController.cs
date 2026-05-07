using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class DesignationController : BaseController
    {
        private readonly DesignationServices _services;
        public DesignationController(DesignationServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllUniversities()
        {
            return new JsonResult(new { success = true, data = _services.GetAllDesignation(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] DesignationRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddDesignation(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] DesignationRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveDesignation(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}