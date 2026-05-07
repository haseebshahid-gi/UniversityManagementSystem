using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class SubjectTypeController:BaseController
    {
        private readonly SubjectTypeServices _services;
        public SubjectTypeController(SubjectTypeServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllSubjectType()
        {
            return new JsonResult(new { success = true, data = _services.GetAllSubjectType(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] SubjectTypeRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddSubjectType(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] SubjectTypeRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveSubjectType(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
