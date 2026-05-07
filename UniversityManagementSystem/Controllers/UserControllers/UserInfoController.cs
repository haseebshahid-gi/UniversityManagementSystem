using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Services.UserServices;

namespace UniversityManagementSystem.Controllers
{
    public class UserInfoController : BaseController
    {
        private readonly UserInfoServices _userInfoServices;

        public UserInfoController(UserInfoServices userInfoServices)
        {
            _userInfoServices = userInfoServices;
        }

        [HttpGet]
        public ActionResult GetAllUsers()
        {
            return new JsonResult(new
            {
                success = true,
                data = _userInfoServices.GetAllUserInfo(),
                message = "Users retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateUser([FromForm] UserInfoRequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userInfoServices.AddUserInfo(requestDTO),
                message = "User created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteUser([FromForm] UserInfoRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userInfoServices.RemoveUserInfo(request.Id),
                message = "User deleted successfully"
            });
        }
    }
}
