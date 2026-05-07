using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Repositories;

namespace UniversityManagementSystem.Services
{
    public class FacultyServices
    {
        private readonly IFaculty _faculty;
        public FacultyServices(IFaculty faculty)
        {
            _faculty = faculty;
        }
        public Faculty AddFaculty(FacultyRequestDTO request)
        {
            Faculty faculty = FacultyDTOMapper.FacultyDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<FacultyResponseDTO> GetAllFaculty()
        {
            List<Faculty> list = _faculty.GetAll().ToList();
            return FacultyDTOMapper.EntitiesToFacultyDTOs(list);
        }
        public bool RemoveFaculty(int? id)
        {
            Faculty faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
