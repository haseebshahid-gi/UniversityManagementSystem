using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOMappers.UserDTOMappers
{
    public class UserTypeDTOMappers
    {
        public static UserType UserTypeDTOToEntityMapper(UserTypeRequestDTO user)
        {
            UserType userInfo = new UserType();
            userInfo.UserTypeName = user.UserTypeName;
            userInfo.UserTypeCode = user.UserTypeCode;
            userInfo.IsActive = true;
            return userInfo;
        }
        public static UserType UserTypeDTOToEditEntityMapper(UserTypeRequestDTO users, UserType info)
        {
            info.UserTypeName = users.UserTypeName;
            info.UserTypeCode = users.UserTypeCode;
            info.UpdatedAt = DateTime.Now;
            return info;
        }
        public static UserTypeResponseDTO EntityToUserTypeDTO(UserType userinfo)
        {
            UserTypeResponseDTO degree = new UserTypeResponseDTO();
            degree.Id = userinfo.Id;
            degree.UserTypeCode = userinfo.UserTypeCode;
            degree.UserTypeName = userinfo.UserTypeName;
            degree.IsActive = userinfo.IsActive;
            degree.UpdatedAt = DateTime.Now;
            degree.CreatedAt = DateTime.Now;
            degree.GlobalId = userinfo.GlobalId;
            return degree;
        }
        public static List<UserTypeResponseDTO> EntitiesToUserTypeDTOs(List<UserType> Levels)
        {
            List<UserTypeResponseDTO> userTypeResponseDTOs = new List<UserTypeResponseDTO>();
            foreach (UserType degreeLevel in Levels)
            {
                UserTypeResponseDTO userTypeResponseDTO = EntityToUserTypeDTO(degreeLevel);
                userTypeResponseDTOs.Add(userTypeResponseDTO);
            }
            return userTypeResponseDTOs;
        }
    }
}
