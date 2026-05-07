using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO
{
    public class UserRightAlocRequestDTO
    {
        public int Id { get; set; }
        public int UserRightID { get; set; }
        public UserRight UserRight { get; set; }
        public int UserTypeId { get; set; }
        public UserType UserType { get; set; }
    }
}
