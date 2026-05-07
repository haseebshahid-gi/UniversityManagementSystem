using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Interfaces.IUserType
{
    public interface IUserRight:IBaseRepository<UserRight>
    {
        public void Save();
    }
}
