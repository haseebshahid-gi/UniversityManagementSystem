using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class RoomDTOMapper
    {
        public static Room RoomDTOToEntityMapper(RoomRequestDTO dto)
        {
            Room entity = new Room();
            entity.RoomName = dto.RoomName;
            entity.Code = dto.Code;
            entity.Description = dto.Description;
            entity.EstablishedIn = dto.EstablishedIn;
            entity.Address = dto.Address;
            entity.FloorId = dto.FloorId;
            entity.IsActive = true;
            return entity;
        }

        public static Room RoomDTOToEntityMapper(Room entity, RoomRequestDTO dto)
        {
            entity.RoomName = dto.RoomName;
            entity.Code = dto.Code;
            entity.Description = dto.Description;
            entity.EstablishedIn = dto.EstablishedIn;
            entity.Address = dto.Address;
            entity.FloorId = dto.FloorId;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static RoomResponseDTO EntityToRoomDTO(Room entity)
        {
            RoomResponseDTO response = new RoomResponseDTO();
            response.Id = entity.Id;
            response.RoomName = entity.RoomName;
            response.Code = entity.Code;
            response.Description = entity.Description;
            response.EstablishedIn = entity.EstablishedIn;
            response.Address = entity.Address;
            response.FloorId = entity.FloorId;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<RoomResponseDTO> EntitiesToRoomDTOs(List<Room> entities)
        {
            List<RoomResponseDTO> responseList = new List<RoomResponseDTO>();
            foreach (Room entity in entities)
            {
                responseList.Add(EntityToRoomDTO(entity));
            }
            return responseList;
        }
    }
}
