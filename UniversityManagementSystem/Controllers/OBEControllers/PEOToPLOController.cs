using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class PEOToPLOController : BaseController
    {
        private readonly PEOToPLOServices _peoToPloServices;

        public PEOToPLOController(PEOToPLOServices peoToPloServices)
        {
            _peoToPloServices = peoToPloServices;
        }

        [HttpGet]
        public ActionResult GetAllMappings()
        {
            return new JsonResult(new
            {
                success = true,
                data = _peoToPloServices.GetAllPEOToPLO(),
                message = "Mappings retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateMapping([FromForm] PEOToPLORequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _peoToPloServices.AddPEOToPLO(requestDTO),
                message = "Mapping created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteMapping([FromForm] PEOToPLORequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _peoToPloServices.RemovePEOToPLO(request.Id),
                message = "Mapping deleted successfully"
            });
        }
    }
}
