using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class InstituteServices
    {
        private readonly IInstitute _faculty;
        public InstituteServices(IInstitute faculty)
        {
            _faculty = faculty;
        }
        public Institute AddInstitute(InstituteRequestDTO request)
        {
            Institute faculty = InstituteDTOMapper.InstituteDTOToEntityMapper(request);
            faculty.CreatedAt = DateTime.Now;
            _faculty.Add(faculty);
            _faculty.Save();
            return faculty;
        }
        public List<InstituteResponseDTO> GetAllInstitute()
        {
            List<Institute> list = _faculty.GetAll().ToList();
            return InstituteDTOMapper.EntitiesToInstituteDTOs(list);
        }
        public bool RemoveInstitute(int? id)
        {
            Institute faculty = _faculty.Get(ans => ans.Id == id);
            _faculty.Remove(faculty);
            _faculty.Save();
            return true;
        }
    }
}
