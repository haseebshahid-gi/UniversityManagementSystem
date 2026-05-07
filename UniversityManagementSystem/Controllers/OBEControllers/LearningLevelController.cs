using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class LearningLevelController : BaseController
    {
        private readonly LearningLevelServices _services;
        public LearningLevelController(LearningLevelServices services)
        {
            _services = services;
        }
        [HttpGet]
        public ActionResult GetAllLearningLevel()
        {
            return new JsonResult(new { success = true, data = _services.GetAll(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] LearningLevelRequestDTO requestDTO)
        {
            return new JsonResult(new { success = true, data = _services.AddLearningLevel(requestDTO), message = "Created Successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] LearningLevelRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.RemoveLearningLevel(request.Id), message = "Deleted" });
        }
    }
}
