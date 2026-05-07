using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class RoomFeatureAlocServices
    {
        private readonly IRoomFeatureAloc _faculty;
        public RoomFeatureAlocServices(IRoomFeatureAloc faculty)
        {
            _faculty = faculty;
        }
        public RoomFeatureAllocation AddRoomFeatureAloc(RoomFeatureAlocRequestDTO request)
        {
            RoomFeatureAllocation faculty = RoomFeatureAllocationDTOMapper.RoomFeatureAllocationDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<RoomFeatureAlocResponseDTO> GetAllRoomFeatureAloc()
        {
            List<RoomFeatureAllocation> list = _faculty.GetAll().ToList();
            return RoomFeatureAllocationDTOMapper.EntitiesToRoomFeatureAllocationDTOs(list);
        }
        public bool RemoveRoomFeatureAloc(int? id)
        {
            RoomFeatureAllocation faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
