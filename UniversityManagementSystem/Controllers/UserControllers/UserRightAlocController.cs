using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Services.UserServices;

namespace UniversityManagementSystem.Controllers
{
    public class UserRightAllocController : BaseController
    {
        private readonly UserRightAlocServices _userRightAllocServices;

        public UserRightAllocController(UserRightAlocServices userRightAllocServices)
        {
            _userRightAllocServices = userRightAllocServices;
        }

        [HttpGet]
        public ActionResult GetAllUserRightAllocs()
        {
            return new JsonResult(new
            {
                success = true,
                data = _userRightAllocServices.GetAll(),
                message = "User right allocations retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateUserRightAlloc([FromForm] UserRightAlocRequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userRightAllocServices.AddUserRightAloc(requestDTO),
                message = "User right allocation created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteUserRightAlloc([FromForm] UserRightAlocRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userRightAllocServices.RemoveUserRightAloc(request.Id),
                message = "User right allocation deleted successfully"
            });
        }
    }
}
