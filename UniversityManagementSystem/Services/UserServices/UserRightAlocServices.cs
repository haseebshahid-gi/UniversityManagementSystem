using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Services.UserServices
{
    public class UserRightAlocServices
    {
        private readonly IUserRightAloc _userRightAloc;
        public UserRightAlocServices(IUserRightAloc userType)
        {
            _userRightAloc = userType;
        }
        public UserRightAloc AddUserRightAloc(UserRightAlocRequestDTO request)
        {
            UserRightAloc type = UserRightAlocDTOMapper.UserRightAlocDTOToEntityMapper(request);
            type.CreatedAt = DateTime.Now;
            _userRightAloc.Add(type);
            _userRightAloc.Save();
            return type;
        }
        public List<UerRightAlocResponseDTO> GetAll()
        {
            List<UserRightAloc> learnings = _userRightAloc.GetAll().ToList();
            return UserRightAlocDTOMapper.EntitiesToUserRightAlocDTOs(learnings);
        }
        public bool RemoveUserRightAloc(int? id)
        {
            UserRightAloc levels = _userRightAloc.Get(ans => ans.Id == id);
            _userRightAloc.Remove(levels);
            _userRightAloc.Save();
            return true;
        }
    }
}
