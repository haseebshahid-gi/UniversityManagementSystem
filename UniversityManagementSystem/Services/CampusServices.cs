using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class CampusServices
    {
        private readonly ICampus _degree;
        public CampusServices(ICampus building)
        {
            _degree = building;
        }
        public Campus AddCampus(CampusRequestDTO request)
        {
            Campus degree = CampusDTOMapper.CampusDTOToEntityMapper(request);
            degree.CreatedAt = DateTime.Now;
            _degree.Add(degree);
            _degree.Save();
            return degree;
        }
        public List<CampusResponseDTO> GetAllCampus()
        {
            List<Campus> list = _degree.GetAll().ToList();
            return CampusDTOMapper.EntitiesToCampusDTOs(list);
        }
        public bool RemoveCampus(int? id)
        {
            Campus degree = _degree.Get(ans => ans.Id == id);
            _degree.Remove(degree);
            _degree.Save();
            return true;
        }
    }
}
