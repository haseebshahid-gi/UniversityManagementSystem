using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class FloorServices
    {
        private readonly IFloor _faculty;
        public FloorServices(IFloor faculty)
        {
            _faculty = faculty;
        }
        public Floor AddFloor(FloorRequestDTO request)
        {
            Floor faculty = FloorDTOMapper.FloorDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<FloorResponseDTO> GetAllFloor()
        {
            List<Floor> list = _faculty.GetAll().ToList();
            return FloorDTOMapper.EntitiesToFloorDTOs(list);
        }
        public bool RemoveFloor(int? id)
        {
            Floor faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
