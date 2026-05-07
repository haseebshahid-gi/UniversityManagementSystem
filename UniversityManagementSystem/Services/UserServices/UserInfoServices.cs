using UniversityManagementSystem.DTOMappers.OBEDTOMappers;
using UniversityManagementSystem.DTOMappers.UserTypeDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Models.OBE;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Services.UserServices
{
    public class UserInfoServices
    {
        private readonly IUserInfo info;
        public UserInfoServices(IUserInfo infos)
        {
            info = infos;
        }
        public UserInfo AddUserInfo(UserInfoRequestDTO request)
        {
            UserInfo level = UserInfoDTOMappers.UserInfoDTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            info.Add(level);
            info.Save();
            return level;
        }
        public List<UserInfoResponseDTO> GetAllUserInfo()
        {
            List<UserInfo> learnings = info.GetAll().ToList();
            return UserInfoDTOMappers.EntitiesToUserInfoDTOs(learnings);
        }
        public bool RemoveUserInfo(int? id)
        {
            UserInfo levels = info.Get(ans => ans.Id == id);
            info.Remove(levels);
            info.Save();
            return true;
        }
    }
}
