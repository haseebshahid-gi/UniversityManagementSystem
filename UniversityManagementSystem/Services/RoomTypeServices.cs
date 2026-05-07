using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class RoomTypeServices
    {
        private readonly IRoomType _roomType;
        public RoomTypeServices(IRoomType roomType)
        {
            _roomType = roomType;
        }
        public RoomType AddRoomType(RoomTypeRequestDTO request)
        {
            RoomType roomType = RoomTypeDTOMappers.RoomTypeDTOToEntityMapper(request);
            roomType.CreatedAt = DateTime.Now;
            _roomType.Add(roomType);
            _roomType.Save();
            return roomType;
        }
        public List<RoomTypeResponseDTO> GetAllRoomType()
        {
            List<RoomType> list = _roomType.GetAll().ToList();
            return RoomTypeDTOMappers.EntitiesToRoomTypeDTOs(list);
        }
        public bool RemoveRoomType(int? id)
        {
            RoomType subjectType = _roomType.Get(ans => ans.Id == id);
            _roomType.Remove(subjectType);
            _roomType.Save();
            return true;
        }
    }
}
