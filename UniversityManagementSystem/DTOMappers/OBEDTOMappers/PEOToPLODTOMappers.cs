using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOMappers
{
    public class PEOToPLODTOMapper
    {
        public static PEOToPLO PEOToPLODTOToEntityMapper(PEOToPLORequestDTO dto)
        {
            PEOToPLO entity = new PEOToPLO();
            entity.Weightage = dto.Weightage;
            entity.PEOId = dto.PEOId;
            entity.PLOId = dto.PLOId;
            entity.IsActive = true;
            return entity;
        }

        public static PEOToPLO PEOToPLODTOToEditEntityMapper(PEOToPLO entity, PEOToPLORequestDTO dto)
        {
            entity.Weightage = dto.Weightage;
            entity.PEOId = dto.PEOId;
            entity.PLOId = dto.PLOId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static PEOToPLOResponseDTO EntityToPEOToPLODTO(PEOToPLO entity)
        {
            PEOToPLOResponseDTO response = new PEOToPLOResponseDTO();
            response.Id = entity.Id;
            response.Weightage = entity.Weightage;
            response.PEOId = entity.PEOId;
            response.PLOId = entity.PLOId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<PEOToPLOResponseDTO> EntitiesToPEOToPLODTOs(List<PEOToPLO> entities)
        {
            List<PEOToPLOResponseDTO> responseList = new List<PEOToPLOResponseDTO>();
            foreach (PEOToPLO entity in entities)
            {
                responseList.Add(EntityToPEOToPLODTO(entity));
            }
            return responseList;
        }
    }
}