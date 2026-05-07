using Azure;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class RoomTypeAllocationDTOMapper
    {
        public static RoomTypeAllocation RoomTypeAllocationDTOToEntityMapper(RoomTypeAlocRequestDTO dto)
        {
            RoomTypeAllocation entity = new RoomTypeAllocation();
            entity.RoomId = dto.RoomId;
            entity.RoomTypeId = dto.RoomTypeId;
            return entity;
        }

        public static RoomTypeAllocation RoomTypeAllocationDTOToEntityMapper(RoomTypeAllocation entity, RoomTypeAlocRequestDTO dto)
        {
            entity.RoomId = dto.RoomId;
            entity.RoomTypeId = dto.RoomTypeId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static RoomTypeAlocResponseDTO EntityToRoomTypeAllocationDTO(RoomTypeAllocation entity)
        {
            RoomTypeAlocResponseDTO response = new RoomTypeAlocResponseDTO();
            response.Id = entity.Id;
            response.RoomId = entity.RoomId;
            response.RoomTypeId = entity.RoomTypeId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<RoomTypeAlocResponseDTO> EntitiesToRoomTypeAllocationDTOs(List<RoomTypeAllocation> entities)
        {
            List<RoomTypeAlocResponseDTO> responseList = new List<RoomTypeAlocResponseDTO>();
            foreach (RoomTypeAllocation entity in entities)
            {
                responseList.Add(EntityToRoomTypeAllocationDTO(entity));
            }
            return responseList;
        }
    }
}
