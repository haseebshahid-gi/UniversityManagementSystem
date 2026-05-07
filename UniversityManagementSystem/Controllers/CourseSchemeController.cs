using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class CourseSchemeController : BaseController
    {
        private readonly CourseSchemeServices _services;
        public CourseSchemeController(CourseSchemeServices services)
        {
            _services = services;
        }

        [HttpGet]
        public ActionResult GetAllCourseSchemes()
        {
            return new JsonResult(new { success = true, data = _services.GetAllCourseScheme(), message = "Searched Successfully" });
        }

        [HttpPost]
        public ActionResult Post([FromForm] CourseSchemeRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.AddCourseScheme(request), message = "Created Successfully" });
        }

        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] CourseSchemeRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _services.RemoveCourseScheme(request.Id), message = "Deleted Successfully" });
        }
    }
}
