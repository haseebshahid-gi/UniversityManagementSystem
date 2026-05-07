using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Services;

namespace UniversityManagementSystem.Controllers
{
    public class UniversityController : BaseController
    {
        private readonly UniversityServices _universityServices;
        public UniversityController(UniversityServices universityServices)
        {
            _universityServices = universityServices;
        }
        [HttpGet]
        public ActionResult GetAllUniversities()
        {
            return new JsonResult(new { succes = true, data = _universityServices.GetAllUniversity(), message = "Created successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] UniversityRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _universityServices.AddUniversity(request), message = "Searched successfully" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] UniversityRequestDTO request)
        {
            return new JsonResult(new { success = true, data = _universityServices.RemoveUniversity(request.Id), message = "Deleted Succesfully" });
        }
    }
}