using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Services.UserServices;

namespace UniversityManagementSystem.Controllers
{
    public class UserTypeController : BaseController
    {
        private readonly UserTypeServices _userTypeServices;

        public UserTypeController(UserTypeServices userTypeServices)
        {
            _userTypeServices = userTypeServices;
        }

        [HttpGet]
        public ActionResult GetAllUser()
        {
            return new JsonResult(new
            {
                success = true,
                data = _userTypeServices.GetAllUserType(),
                message = "User  types retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateUser([FromForm] UserTypeRequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userTypeServices.AddUserType(requestDTO),
                message = "User  type created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteUser ([FromForm] UserTypeRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userTypeServices.RemoveUserType(request.Id),
                message = "User  type deleted successfully"
            });
        }
    }
}
