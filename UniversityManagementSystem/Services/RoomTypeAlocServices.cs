using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class RoomTypeAlocServices
    {
        private readonly IRoomTypeAloc _faculty;
        public RoomTypeAlocServices(IRoomTypeAloc faculty)
        {
            _faculty = faculty;
        }
        public RoomTypeAllocation AddRoomTypeAloc(RoomTypeAlocRequestDTO request)
        {
            RoomTypeAllocation faculty = RoomTypeAllocationDTOMapper.RoomTypeAllocationDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<RoomTypeAlocResponseDTO> GetAllRoomTypeAloc()
        {
            List<RoomTypeAllocation> list = _faculty.GetAll().ToList();
            return RoomTypeAllocationDTOMapper.EntitiesToRoomTypeAllocationDTOs(list);
        }
        public bool RemoveRoomTypeAloc(int? id)
        {
            RoomTypeAllocation faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
