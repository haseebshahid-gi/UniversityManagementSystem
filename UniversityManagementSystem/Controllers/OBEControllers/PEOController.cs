using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class PEOController:BaseController
    {
        private readonly PEOServices _pEOServices;
        public PEOController(PEOServices pEOServices)
        {
            _pEOServices = pEOServices;
        }
        [HttpGet]
        public ActionResult GetAllPEOs()
        {
            return new JsonResult(new { success = true, data = _pEOServices.GetAllPEO(), message = "Searched Successfully" });
        }
        [HttpPost]
        public ActionResult Post([FromForm] PEORequestDTO requestDTO)
        {
            return new JsonResult(new { success = true, data = _pEOServices.AddPEO(requestDTO), message = "Created Successfuly" });
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] PEORequestDTO request)
        {
            return new JsonResult(new { success = true, data = _pEOServices.RemovePEO(request.Id), message = "Deleted" });
        }
    }
}
