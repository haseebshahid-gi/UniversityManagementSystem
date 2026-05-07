using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Services.UserServices;

namespace UniversityManagementSystem.Controllers
{
    public class UserTypeAllocController : BaseController
    {
        private readonly UserTypeAlocServices _userTypeAllocServices;

        public UserTypeAllocController(UserTypeAlocServices userTypeAllocServices)
        {
            _userTypeAllocServices = userTypeAllocServices;
        }

        [HttpGet]
        public ActionResult GetAllUserTypeAllocs()
        {
            return new JsonResult(new
            {
                success = true,
                data = _userTypeAllocServices.GetUserTypeAloc(),
                message = "User type allocations retrieved successfully"
            });
        }

        [HttpPost]
        public ActionResult CreateUserTypeAlloc([FromForm] UserTypeAlocRequestDTO requestDTO)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userTypeAllocServices.AddUserTypeAloc(requestDTO),
                message = "User type allocation created successfully"
            });
        }

        [HttpPost("Delete")]
        public IActionResult DeleteUserTypeAlloc([FromForm] UserTypeAlocRequestDTO request)
        {
            return new JsonResult(new
            {
                success = true,
                data = _userTypeAllocServices.RemoveUserTypeAloc(request.Id),
                message = "User type allocation deleted successfully"
            });
        }
    }
}
