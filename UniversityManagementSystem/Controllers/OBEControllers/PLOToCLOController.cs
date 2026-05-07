using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class PLOToCLOController : BaseController
    {
        private readonly PLOToCLOServices _ploToCloServices;

        public PLOToCLOController(PLOToCLOServices ploToCloServices)
        {
            _ploToCloServices = ploToCloServices;
        }

        [HttpGet]
        public ActionResult GetAllMappings()
        {
            return new JsonResult(new
            {
                success = true,
                data = _ploToCloServices.GetAllPLOToCLO(),
                message = "PLO-CLO mappings retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateMapping([FromForm] PLOToCLORequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _ploToCloServices.AddPLOToCLO(requestDTO),
                message = "PLO-CLO mapping created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteMapping([FromForm] PLOToCLORequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _ploToCloServices.RemovePLOToCLO(request.Id),
                message = "PLO-CLO mapping deleted successfully"
            });
        }
    }
}
