using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Services.UserServices;

namespace UniversityManagementSystem.Controllers
{
    public class UserRightController : BaseController
    {
        private readonly UserRightServices _userRightServices;

        public UserRightController(UserRightServices userRightServices)
        {
            _userRightServices = userRightServices;
        }

        [HttpGet]
        public ActionResult GetAllUserRights()
        {
            return new JsonResult(new
            {
                success = true,
                data = _userRightServices.GetAll(),
                message = "User rights retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateUserRight([FromForm] UserRightRequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userRightServices.AddUserRight(requestDTO),
                message = "User right created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteUserRight([FromForm] UserRightRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userRightServices.RemoveUserRight(request.Id),
                message = "User right deleted successfully"
            });
        }
    }
}
