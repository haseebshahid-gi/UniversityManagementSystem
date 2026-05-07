using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class LearningTypeController : BaseController
    {
        private readonly LearninTypeServices _services;
        public LearningTypeController(LearninTypeServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllLearningType()
        {
            return new JsonResult(new { success = true, data = _services.GetAll(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] LearningTypeRequest requestDTO)
        {
            return new JsonResult(new { success = true, data = _services.AddLearningType(requestDTO), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] LearningTypeRequest request)
        {
            return new JsonResult(new { success = true, data = _services.RemoveLearningType(request.Id), message = "Deleted" });
        }
    }
}
