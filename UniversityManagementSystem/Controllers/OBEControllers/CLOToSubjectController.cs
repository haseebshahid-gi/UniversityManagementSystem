using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class CLOToSubjectController : BaseController
    {
        private readonly CLOToSubjectServices _cloToSubjectServices;

        public CLOToSubjectController(CLOToSubjectServices cloToSubjectServices)
        {
            _cloToSubjectServices = cloToSubjectServices;
        }

        [HttpGet]
        public ActionResult GetAllMappings()
        {
            return new JsonResult(new
            {
                success = true,
                data = _cloToSubjectServices.GetAllCLOToSubject(),
                message = "CLO-Subject mappings retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateMapping([FromForm] CLOToSubjectRequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _cloToSubjectServices.AddCLOToSubject(requestDTO),
                message = "CLO-Subject mapping created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteMapping([FromForm] CLOToSubjectRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _cloToSubjectServices.RemoveCLOToSubject(request.Id),
                message = "CLO-Subject mapping deleted successfully"
            });
        }
    }
}
