using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Services.OBEServices;

namespace UniversityManagementSystem.Controllers.OBEControllers
{
    public class PLOController : BaseController
    {
        private readonly PLOServices _pLOServices;

        public PLOController(PLOServices pLOServices)
        {
            _pLOServices = pLOServices;
        }

        [HttpGet]
        public ActionResult GetAllPLOs()
        {
            return new JsonResult(new { success = true, data = _pLOServices.GetAllPLO(), message = "Searched Successfully" });
        }

        [HttpPost]
        public ActionResult Post([FromForm] PLORequestDTO requestDTO)
        {
            return new JsonResult(new { success = true, data = _pLOServices.AddPLO(requestDTO), message = "Created Successfully" });
        }

        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] PLORequestDTO request)
        {
            return new JsonResult(new { success = true, data = _pLOServices.RemovePLO(request.Id), message = "Deleted" });
        }
    }
}
