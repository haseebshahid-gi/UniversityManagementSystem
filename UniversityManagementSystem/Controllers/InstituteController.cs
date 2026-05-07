using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class InstituteController:BaseController
    {
        private readonly InstituteServices _services;
        public InstituteController(InstituteServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetInstitute()
        {
            return new JsonResult(new { success = true, data = _services.GetAllInstitute(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] InstituteRequestDTO requestDTO)
        {
            return new JsonResult(new { success = true, data = _services.AddInstitute(requestDTO), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] InstituteRequestDTO institute)
        {
            return new JsonResult(new { success = true, data = _services.RemoveInstitute(institute.Id), message = "Deleted Successfully" });
        }
    }
}
