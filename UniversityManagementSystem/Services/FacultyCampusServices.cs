using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class FacultyCampusServices
    {
        private readonly IFacultyCampus _faculty;
        public FacultyCampusServices(IFacultyCampus faculty)
        {
            _faculty = faculty;
        }
        public FacultyCampus AddFacultyCampus(FacultyCampusRequestDTO request)
        {
            FacultyCampus faculty = FacultyCampusDTOMapper.FacultyCampusDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<FacultyCampusResponseDTO> GetAllFacultyCampus()
        {
            List<FacultyCampus> list = _faculty.GetAll().ToList();
            return FacultyCampusDTOMapper.EntitiesToFacultyCampusDTOs(list);
        }
        public bool RemoveFacultyCampus(int? id)
        {
            FacultyCampus faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
