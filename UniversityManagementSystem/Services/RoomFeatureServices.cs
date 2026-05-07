using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class RoomFeatureServices
    {
        private readonly IRoomFeature _roomFeature;
        public RoomFeatureServices(IRoomFeature roomFeature)
        {
            _roomFeature = roomFeature;
        }
        public RoomFeature AddRoomFeature(RoomFeatureRequestDTO request)
        {
            RoomFeature room = RoomFeatureDTOMappers.RoomFeatureDTOToEntityMapper(request);
            room.CreatedAt = DateTime.Now;
            _roomFeature.Add(room);
            _roomFeature.Save();
            return room; 
        }
        public List<RoomFeatureResponseDTO> GetAllRoomFeature()
        {
            List<RoomFeature> list = _roomFeature.GetAll().ToList();
            return RoomFeatureDTOMappers.EntitiesToRoomFeatureDTOs(list);
        }
        public bool RemoveRoomFeature(int? id)
        {
            RoomFeature feature = _roomFeature.Get(ans => ans.Id == id);
            _roomFeature.Remove(feature);
            _roomFeature.Save();
            return true;
        }
    }
}