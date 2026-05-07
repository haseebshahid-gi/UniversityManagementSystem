using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOs.ResponseDTO.UserResponse
{
    public class UerRightAlocResponseDTO:BaseResponseDTO
    {
        public int UserRightID { get; set; }
        public UserRight UserRight { get; set; }
        public int UserTypeId { get; set; }
        public UserType UserType { get; set; }
    }
}
