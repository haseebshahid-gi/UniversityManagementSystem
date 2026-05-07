namespace UniversityManagementSystem.DTOs.ResponseDTO.UserResponse
{
    public class UserRightResponseDTO:BaseResponseDTO
    {
        public string RightCode { get; set; }
        public string UserRightName { get; set; }
        public string URL { get; set; }
        public string TabName { get; set; }
    }
}
