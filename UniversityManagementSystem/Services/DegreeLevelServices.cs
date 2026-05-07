using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class DegreeLevelServices
    {
        private readonly IDegreeLevel _degree;
        public DegreeLevelServices(IDegreeLevel degree)
        {
            _degree = degree;
        }
        public DegreeLevel AddDegreeLevel(DegreeLevelRequestDTO request)
        {
            DegreeLevel degree = DegreeLevelDTOMappers.DegreeLevelDTOToEntityMapper(request);
            degree.CreatedAt = DateTime.Now;
            _degree.Add(degree);
            _degree.Save();
            return degree;
        }
        public List<DegreeLevelResponseDTO> GetAllDegreeLevel()
        {
            List<DegreeLevel> list = _degree.GetAll().ToList();
            return DegreeLevelDTOMappers.EntitiesToDegreeLevelDTOs(list);
        }
        public bool RemoveDegreeLevel(int? id)
        {
            DegreeLevel degree = _degree.Get(ans => ans.Id == id);
            _degree.Remove(degree);
            _degree.Save();
            return true;
        }
    }
}
