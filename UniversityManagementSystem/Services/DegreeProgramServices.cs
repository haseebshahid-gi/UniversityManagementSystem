using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class DegreeProgramServices
    {
        private readonly IDegreeProgram _degree;
        public DegreeProgramServices(IDegreeProgram building)
        {
            _degree = building;
        }
        public DegreeProgram AddDegreeProgram(DegreeProgramRequestDTO request)
        {
            DegreeProgram degree = DegreeProgramDTOMapper.DegreeProgramDTOToEntityMapper(request);
            degree.CreatedAt = DateTime.Now;
            _degree.Add(degree);
            _degree.Save();
            return degree;
        }
        public List<DegreeProgramResponseDTO> GetAllDegreeProgram()
        {
            List<DegreeProgram> list = _degree.GetAll().ToList();
            return DegreeProgramDTOMapper.EntitiesToDegreeProgramDTOs(list);
        }
        public bool RemoveDegreeProgram(int? id)
        {
            DegreeProgram degree = _degree.Get(ans => ans.Id == id);
            _degree.Remove(degree);
            _degree.Save();
            return true;
        }
    }
}
