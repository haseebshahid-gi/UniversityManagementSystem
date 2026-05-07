using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOMappers.UserDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Services.UserServices
{
    public class UserTypeAlocServices
    {
        private readonly IUserTypeAloc _userTypeAloc;
        public UserTypeAlocServices(IUserTypeAloc userType)
        {
            _userTypeAloc = userType;
        }
        public UserTypeAloc AddUserTypeAloc(UserTypeAlocRequestDTO request)
        {
            UserTypeAloc type = UserTypeAlocDTOMapper.UserTypeAlocDTOToEntityMapper(request);
            type.CreatedAt = DateTime.Now;
            _userTypeAloc.Add(type);
            _userTypeAloc.Save();
            return type;
        }
        public List<UserTypeAlocResponseDTO> GetUserTypeAloc()
        {
            List<UserTypeAloc> learnings = _userTypeAloc.GetAll().ToList();
            return UserTypeAlocDTOMapper.EntitiesToUserTypeAlocDTOs(learnings);
        }
        public bool RemoveUserTypeAloc(int? id)
        {
            UserTypeAloc levels = _userTypeAloc.Get(ans => ans.Id == id);
            _userTypeAloc.Remove(levels);
            _userTypeAloc.Save();
            return true;
        }
    }
}
