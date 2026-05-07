using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class SubjectController:BaseController
    {
        private readonly SubjectServices _services;
        public SubjectController(SubjectServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllSubject()
        {
            return new JsonResult(new { success = true, data = _services.GetAllSubject(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] SubjectRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddSubject(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] SubjectRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveSubject(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
