using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class BuildingServices
    {
        private readonly IBuilding _degree;
        public BuildingServices(IBuilding building)
        {
            _degree = building;
        }
        public Building AddBuilding(BuildingRequestDTO request)
        {
            Building degree = BuildingDTOMapper.BuildingDTOToEntityMapper(request);
            degree.CreatedAt = DateTime.Now;
            _degree.Add(degree);
            _degree.Save();
            return degree;
        }
        public List<BuildingResponseDTO> GetAllBuilding()
        {
            List<Building> list = _degree.GetAll().ToList();
            return BuildingDTOMapper.EntitiesToBuildingDTOs(list);
        }
        public bool RemoveBuilding(int? id)
        {
            Building degree = _degree.Get(ans => ans.Id == id);
            _degree.Remove(degree);
            _degree.Save();
            return true;
        }
    }
}
