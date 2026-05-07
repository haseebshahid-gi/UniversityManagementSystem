using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOMappers.UserDTOMappers
{
    public class UserRightDTOMappers
    {
        public static UserRight UserRightDTOToEntityMapper(UserRightRequestDTO user)
        {
            UserRight userRight = new UserRight();
            userRight.UserRightName = user.UserRightName;
            userRight.URL = user.URL;
            userRight.TabName= user.TabName;
            userRight.RightCode = user.RightCode;
            userRight.IsActive = true;
            return userRight;
        }
        public static UserRight UserRightDTOToEditEntityMapper(UserRightRequestDTO users, UserRight info)
        {
           info.RightCode = users.RightCode;
            info.UserRightName= users.UserRightName;
            info.URL = users.URL;
            info.TabName= users.TabName;
            info.UpdatedAt = DateTime.Now;
            return info;
        }
        public static UserRightResponseDTO EntityToUserRightDTO(UserRight userinfo)
        {
            UserRightResponseDTO degree = new UserRightResponseDTO();
            degree.Id = userinfo.Id;
            degree.RightCode = userinfo.RightCode;
            degree.UserRightName = userinfo.UserRightName;
            degree.URL = userinfo.URL;
            degree.TabName = userinfo.TabName;
            degree.IsActive = userinfo.IsActive;
            degree.UpdatedAt = DateTime.Now;
            degree.CreatedAt = DateTime.Now;
            degree.GlobalId = userinfo.GlobalId;
            return degree;
        }
        public static List<UserRightResponseDTO> EntitiesToUseRightDTOs(List<UserRight> Levels)
        {
            List<UserRightResponseDTO> userRightResponseDTOs = new List<UserRightResponseDTO>();
            foreach (UserRight degreeLevel in Levels)
            {
                UserRightResponseDTO userRightResponseDTO = EntityToUserRightDTO(degreeLevel);
                userRightResponseDTOs.Add(userRightResponseDTO);
            }
            return userRightResponseDTOs;
        }
    }
}
