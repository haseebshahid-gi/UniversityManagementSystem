using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class CLOController : BaseController
    {
        private readonly CLOServices _cLOServices;

        public CLOController(CLOServices cLOServices)
        {
            _cLOServices = cLOServices;
        }

        [HttpGet]
        public ActionResult GetAllCLOs()
        {
            return new JsonResult(new
            {
                success = true,
                data = _cLOServices.GetAllCLO(),
                message = "CLOs retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult Post([FromForm] CLORequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _cLOServices.AddCLO(requestDTO),
                message = "CLO created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] CLORequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _cLOServices.RemoveCLO(request.Id),
                message = "CLO deleted successfully"
            });
        }
    }
}
