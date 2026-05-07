using UniversityManagementSystem.Controllers;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOMappers
{
    public class UserRightAlocDTOMapper 
    {
        public static UserRightAloc UserRightAlocDTOToEntityMapper(UserRightAlocRequestDTO dto)
        {
            UserRightAloc entity = new UserRightAloc();
            entity.UserRightID = dto.UserRightID;
            entity.UserTypeId = dto.UserTypeId;
            entity.IsActive = true;
            return entity;
        }

        public static UserRightAloc UserRightAlocDTOToEditEntityMapper(UserRightAloc entity, UserRightAlocRequestDTO dto)
        {
            entity.UserRightID = dto.UserRightID;
            entity.UserTypeId = dto.UserTypeId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static UerRightAlocResponseDTO EntityToUserRightAlocDTO(UserRightAloc entity)
        {
            UerRightAlocResponseDTO response = new UerRightAlocResponseDTO();
            response.Id = entity.Id;
            response.UserRightID = entity.UserRightID;
            response.UserTypeId = entity.UserTypeId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<UerRightAlocResponseDTO> EntitiesToUserRightAlocDTOs(List<UserRightAloc> entities)
        {
            List<UerRightAlocResponseDTO> responseList = new List<UerRightAlocResponseDTO>();
            foreach (UserRightAloc entity in entities)
            {
                responseList.Add(EntityToUserRightAlocDTO(entity));
            }
            return responseList;
        }
    }
}