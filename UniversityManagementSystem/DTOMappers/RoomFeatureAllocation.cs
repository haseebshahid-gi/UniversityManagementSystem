using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class RoomFeatureAllocationDTOMapper
    {
        public static RoomFeatureAllocation RoomFeatureAllocationDTOToEntityMapper(RoomFeatureAlocRequestDTO dto)
        {
            RoomFeatureAllocation entity = new RoomFeatureAllocation();
            entity.RoomId = dto.RoomId;
            entity.RoomFeatureId = dto.RoomFeatureId;
            entity.IsActive = true;
            return entity;
        }

        public static RoomFeatureAllocation RoomFeatureAllocationDTOToEntityMapper(RoomFeatureAllocation entity, RoomFeatureAlocRequestDTO dto)
        {
            entity.RoomId = dto.RoomId;
            entity.RoomFeatureId = dto.RoomFeatureId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static RoomFeatureAlocResponseDTO EntityToRoomFeatureAllocationDTO(RoomFeatureAllocation entity)
        {
            RoomFeatureAlocResponseDTO response = new RoomFeatureAlocResponseDTO();
            response.Id = entity.Id;
            response.RoomId = entity.RoomId;
            response.RoomFeatureId = entity.RoomFeatureId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<RoomFeatureAlocResponseDTO> EntitiesToRoomFeatureAllocationDTOs(List<RoomFeatureAllocation> entities)
        {
            List<RoomFeatureAlocResponseDTO> responseList = new List<RoomFeatureAlocResponseDTO>();
            foreach (RoomFeatureAllocation entity in entities)
            {
                responseList.Add(EntityToRoomFeatureAllocationDTO(entity));
            }
            return responseList;
        }
    }
}
