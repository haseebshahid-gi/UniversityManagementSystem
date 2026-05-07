using UniversityManagementSystem.Controllers;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DTOMappers
{
    public class UserTypeAlocDTOMapper
    {
        public static UserTypeAloc UserTypeAlocDTOToEntityMapper(UserTypeAlocRequestDTO dto)
        {
            UserTypeAloc entity = new UserTypeAloc();
            entity.UserTypeId = dto.UserTypeId;
            entity.UserInfoId = dto.UserInfoId;
            entity.DepartmentId = dto.DepartmentId;
            entity.ProgramId = dto.ProgramId;
            entity.IsActive = true;
            return entity;
        }

        public static UserTypeAloc UserTypeAlocDTOToEntityMapper(UserTypeAloc entity, UserTypeAlocRequestDTO dto)
        {
            entity.UserTypeId = dto.UserTypeId;
            entity.UserInfoId = dto.UserInfoId;
            entity.DepartmentId = dto.DepartmentId;
            entity.ProgramId = dto.ProgramId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static UserTypeAlocResponseDTO EntityToUserTypeAlocDTO(UserTypeAloc entity)
        {
            UserTypeAlocResponseDTO response = new UserTypeAlocResponseDTO();
            response.Id = entity.Id;
            response.UserTypeId = entity.UserTypeId;
            response.UserInfoId = entity.UserInfoId;
            response.DepartmentId = entity.DepartmentId;
            response.ProgramId = entity.ProgramId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<UserTypeAlocResponseDTO> EntitiesToUserTypeAlocDTOs(List<UserTypeAloc> entities)
        {
            List<UserTypeAlocResponseDTO> responseList = new List<UserTypeAlocResponseDTO>();
            foreach (UserTypeAloc entity in entities)
            {
                responseList.Add(EntityToUserTypeAlocDTO(entity));
            }
            return responseList;
        }
    }
}