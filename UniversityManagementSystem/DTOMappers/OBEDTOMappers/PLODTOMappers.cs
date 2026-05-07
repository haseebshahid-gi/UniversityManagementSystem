using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOMappers
{
    public class PLODTOMapper
    {
        public static PLO PLODTOToEntityMapper(PLORequestDTO dto)
        {
            PLO entity = new PLO();
            entity.Description = dto.Description;
            entity.Code = dto.Code;
            entity.DegreeProgramId = dto.DegreeProgramId;
            entity.IsActive = true;
            return entity;
        }

        public static PLO PLODTOToEditEntityMapper(PLO entity, PLORequestDTO dto)
        {
            entity.Description = dto.Description;
            entity.Code = dto.Code;
            entity.DegreeProgramId = dto.DegreeProgramId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static PLOResponseDTO EntityToPLODTO(PLO entity)
        {
            PLOResponseDTO response = new PLOResponseDTO();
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

        public static List<PLOResponseDTO> EntitiesToPLODTOs(List<PLO> entities)
        {
            List<PLOResponseDTO> responseList = new List<PLOResponseDTO>();
            foreach (PLO entity in entities)
            {
                responseList.Add(EntityToPLODTO(entity));
            }
            return responseList;
        }
    }
}