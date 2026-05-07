using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOMappers
{
    public class PEODTOMapper
    {
        public static PEO PEODTOToEntityMapper(PEORequestDTO dto)
        {
            PEO entity = new PEO();
            entity.Description = dto.Description;
            entity.Code = dto.Code;
            entity.DegreeProgramId = dto.DegreeProgramId;
            entity.IsActive = true;
            return entity;
        }

        public static PEO PEODTOToEditEntityMapper(PEO entity, PEORequestDTO dto)
        {
            entity.Description = dto.Description;
            entity.Code = dto.Code;
            entity.DegreeProgramId = dto.DegreeProgramId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static PEOResponseDTO EntityToPEODTO(PEO entity)
        {
            PEOResponseDTO response = new PEOResponseDTO();
            response.Id = entity.Id;
            response.Description = entity.Description;
            response.Code = entity.Code;
            response.DegreeProgramId = entity.DegreeProgramId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<PEOResponseDTO> EntitiesToPEODTOs(List<PEO> entities)
        {
            List<PEOResponseDTO> responseList = new List<PEOResponseDTO>();
            foreach (PEO entity in entities)
            {
                PEOResponseDTO response = EntityToPEODTO(entity);
                responseList.Add(response);
            }
            return responseList;
        }
    }
}