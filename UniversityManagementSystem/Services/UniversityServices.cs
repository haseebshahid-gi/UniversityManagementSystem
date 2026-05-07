using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;
namespace UniversityManagementSystem.Services
{
    public class UniversityServices
    {
        private readonly IUniversityRepository _repository;
        public UniversityServices(IUniversityRepository repository)
        {
            _repository = repository;
        }
        public University AddUniversity(UniversityRequestDTO request)
        {
            University university=UniversityDTOMapper.UniversityDTOToEntityMapper(request);
            university.CreatedAt= DateTime.Now;
            _repository.Add(university);
            _repository.Save();
            return university;
        }
        public List<UniversityResponseDTO> GetAllUniversity()
        {
            List<University> universities=_repository.GetAll().ToList();
            return UniversityDTOMapper.EntitiesToUniversityDTOs(universities);
        }
        public bool RemoveUniversity(int? id)
        {
            University university=_repository.Get(ans=>ans.Id==id);
            _repository.Remove(university);
            _repository.Save();
            return true;
        }
    }
}