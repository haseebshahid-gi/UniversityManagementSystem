using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class RoomFeatureDTOMappers
    {
        public static RoomFeature RoomFeatureDTOToEntityMapper(RoomFeatureRequestDTO requestDTO)
        {
            RoomFeature roomFeature = new RoomFeature();
            roomFeature.RoomFeatureName = requestDTO.RoomFeatureName;
            roomFeature.Description = requestDTO.Description;
            roomFeature.Code =requestDTO.Code;
            roomFeature.IsActive = true;
            return roomFeature;
        }
        public static RoomFeature RoomFeatureDTOToEditEntityMapper(RoomFeatureRequestDTO requestDTO, RoomFeature roomFeature)
        {
            roomFeature.RoomFeatureName = requestDTO.RoomFeatureName;
            roomFeature.Description = requestDTO.Description;
            roomFeature.Code = requestDTO.Code;
            roomFeature.UpdatedAt=DateTime.Now;
            return roomFeature;
        }
        public static RoomFeatureResponseDTO EntityToRoomFeatureDTO(RoomFeature roomFeature)
        {
            RoomFeatureResponseDTO room = new RoomFeatureResponseDTO();
            room.RoomFeatureName=roomFeature.RoomFeatureName;
            room.Description = roomFeature.Description;
            room.Code=roomFeature.Code;
            room.IsActive=roomFeature.IsActive;
            room.UpdatedAt=DateTime.Now;
            room.CreatedAt = DateTime.Now;
            room.GlobalId=roomFeature.GlobalId;
            return room;
        }
        public static List<RoomFeatureResponseDTO> EntitiesToRoomFeatureDTOs(List<RoomFeature>features)
        {
            List<RoomFeatureResponseDTO> responses = new List<RoomFeatureResponseDTO>();
            foreach (RoomFeature feature in features)
            {
                RoomFeatureResponseDTO response = EntityToRoomFeatureDTO(feature);
                responses.Add(response);
            }
            return responses;
        }
    }
}
