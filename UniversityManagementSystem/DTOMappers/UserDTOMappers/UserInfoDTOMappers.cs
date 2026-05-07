using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOMappers.UserTypeDTOMappers
{
    public class UserInfoDTOMappers
    {
        public static UserInfo UserInfoDTOToEntityMapper(UserInfoRequestDTO user)
        {
            UserInfo userInfo = new UserInfo();
            userInfo.UserName = user.UserName;
            userInfo.UiUser = user.UiUser;
            userInfo.UiPass = user.UiPass;
            userInfo.IsActive = true;
            return userInfo;
        }
        public static UserInfo UserInfoDTOToEditEntityMapper(UserInfoRequestDTO users, UserInfo info)
        {
            info.UserName = users.UserName;
            info.UiUser = users.UiUser;
            info.UiPass = users.UiPass;
            info.UpdatedAt= DateTime.Now;
            return info;
        }
        public static UserInfoResponseDTO EntityToUserInfoDTO(UserInfo userinfo)
        {
            UserInfoResponseDTO degree = new UserInfoResponseDTO();
            degree.Id = userinfo.Id;
            degree.UiPass = userinfo.UiPass;
            degree.UiPass = userinfo.UiPass;
            degree.UserName = userinfo.UserName;
            degree.IsActive = userinfo.IsActive;
            degree.UpdatedAt = DateTime.Now;
            degree.CreatedAt = DateTime.Now;
            degree.GlobalId = userinfo.GlobalId;
            return degree;
        }
        public static List<UserInfoResponseDTO> EntitiesToUserInfoDTOs(List<UserInfo> Levels)
        {
            List<UserInfoResponseDTO> userLevelResponseDTOs = new List<UserInfoResponseDTO>();
            foreach (UserInfo degreeLevel in Levels)
            {
                UserInfoResponseDTO userLevelResponseDTO = EntityToUserInfoDTO(degreeLevel);
                userLevelResponseDTOs.Add(userLevelResponseDTO);
            }
            return userLevelResponseDTOs;
        }
    }
}