using UniversityManagementSystem.DTOMappers.UserDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Services.UserServices
{
    public class UserTypeServices
    {
        private readonly IUserType _userType;
        public UserTypeServices (IUserType userType)
        {
            _userType = userType;
        }
        public UserType AddUserType(UserTypeRequestDTO request)
        {
            UserType type = UserTypeDTOMappers.UserTypeDTOToEntityMapper(request);
            type.CreatedAt = DateTime.Now;
            _userType.Add(type);
            _userType.Save();
            return type;
        }
        public List<UserTypeResponseDTO> GetAllUserType()
        {
            List<UserType> learnings = _userType.GetAll().ToList();
            return UserTypeDTOMappers.EntitiesToUserTypeDTOs(learnings);
        }
        public bool RemoveUserType(int? id)
        {
            UserType levels = _userType.Get(ans => ans.Id == id);
            _userType.Remove(levels);
            _userType.Save();
            return true;
        }
    }
}
