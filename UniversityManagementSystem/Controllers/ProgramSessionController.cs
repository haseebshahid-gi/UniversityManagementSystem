using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class ProgramSessionController:BaseController
    {
        private readonly ProgramSessionServices _services;
        public ProgramSessionController(ProgramSessionServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllProgramSession()
        {
            return new JsonResult(new { success = true, data = _services.GetAllProgramSession(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] ProgramSessionRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddProgramSession(request), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] ProgramSessionRequestDTO request)
        {
            {
                return new JsonResult(new { success = true, data = _services.RemoveProgramSession(request.Id), message = "Deleted Successfully" });
            }
        }
    }
}
