using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class RoomServices
    {
        private readonly IRoom _faculty;
        public RoomServices(IRoom faculty)
        {
            _faculty = faculty;
        }
        public Room AddRoom(RoomRequestDTO request)
        {
            Room faculty = RoomDTOMapper.RoomDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<RoomResponseDTO> GetAllRoom()
        {
            List<Room> list = _faculty.GetAll().ToList();
            return RoomDTOMapper.EntitiesToRoomDTOs(list);
        }
        public bool RemoveRoom(int? id)
        {
            Room faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
