using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class RoomTypeDTOMappers
    {
        public static RoomType RoomTypeDTOToEntityMapper(RoomTypeRequestDTO requestDTO)
        {
            RoomType roomType = new RoomType();
            roomType.RoomTypeName = requestDTO.RoomTypeName;
            roomType.Description = requestDTO.Description;
            roomType.Code = requestDTO.Code;
            roomType.IsActive = true;
            return roomType;
        }
        public static RoomType RoomTypeDTOToEditEntityMapper(RoomTypeRequestDTO requestDTO, RoomType roomFeature)
        {
            roomFeature.RoomTypeName = requestDTO.RoomTypeName;
            roomFeature.Description = requestDTO.Description;
            roomFeature.Code = requestDTO.Code;
            roomFeature.UpdatedAt = DateTime.Now;
            return roomFeature;
        }
        public static RoomTypeResponseDTO EntityToRoomTypeDTO(RoomType roomFeature)
        {
            RoomTypeResponseDTO room = new RoomTypeResponseDTO();
            room.RoomTypeName = roomFeature.RoomTypeName;
            room.Description = roomFeature.Description;
            room.Code = roomFeature.Code;
            room.IsActive = roomFeature.IsActive;
            room.UpdatedAt = DateTime.Now;
            room.CreatedAt = DateTime.Now;
            room.GlobalId = roomFeature.GlobalId;
            return room;
        }
        public static List<RoomTypeResponseDTO> EntitiesToRoomTypeDTOs(List<RoomType> features)
        {
            List<RoomTypeResponseDTO> responses = new List<RoomTypeResponseDTO>();
            foreach (RoomType feature in features)
            {
                RoomTypeResponseDTO response = EntityToRoomTypeDTO(feature);
                responses.Add(response);
            }
            return responses;
        }
    }
}
