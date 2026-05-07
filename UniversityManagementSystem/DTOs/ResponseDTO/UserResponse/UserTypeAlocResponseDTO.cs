using UniversityManagementSystem.Models;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOs.ResponseDTO.UserResponse
{
    public class UserTypeAlocResponseDTO:BaseResponseDTO
    {
        public int UserTypeId { get; set; }
        public UserType UserType { get; set; }
        public int UserInfoId { get; set; }
        public UserInfo UserInfo { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public int ProgramId { get; set; }
        public ProgramSession Program { get; set; }
    }
}
