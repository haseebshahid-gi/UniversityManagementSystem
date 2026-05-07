using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Models.OBE;
namespace UniversityManagementSystem.DTOMappers
{
    public class CLOToSubjectDTOMapper
    {
        public static CLOToSubject CLOToSubjectDTOToEntityMapper(CLOToSubjectRequestDTO dto)
        {
            CLOToSubject cloToSubject = new CLOToSubject();
            cloToSubject.CLOId = dto.CLOId;
            cloToSubject.CourseSchemeId = dto.CourseSchemeId;
            cloToSubject.ProgramSessionId = dto.ProgramSessionId;
            cloToSubject.IsActive = true;
            return cloToSubject;
        }

        public static CLOToSubject CLOToSubjectDTOToEditEntityMapper(CLOToSubject entity, CLOToSubjectRequestDTO dto)
        {
            entity.CLOId = dto.CLOId;
            entity.CourseSchemeId = dto.CourseSchemeId;
            entity.ProgramSessionId = dto.ProgramSessionId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static CLOToSubjectResponseDTO EntityToCLOToSubjectDTO(CLOToSubject entity)
        {
            CLOToSubjectResponseDTO response = new CLOToSubjectResponseDTO();
            response.Id = entity.Id;
            response.CLOId = entity.CLOId;
            response.CourseSchemeId = entity.CourseSchemeId;
            response.ProgramSessionId = entity.ProgramSessionId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<CLOToSubjectResponseDTO> EntitiesToCLOToSubjectDTOs(List<CLOToSubject> entities)
        {
            List<CLOToSubjectResponseDTO> responseList = new List<CLOToSubjectResponseDTO>();
            foreach (CLOToSubject entity in entities)
            {
                responseList.Add(EntityToCLOToSubjectDTO(entity));
            }
            return responseList;
        }
    }
}