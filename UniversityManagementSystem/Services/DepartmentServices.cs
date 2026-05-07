using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class DepartmentServices
    {
        private readonly IDepartment _degree;
        public DepartmentServices(IDepartment building)
        {
            _degree = building;
        }
        public Department AddDepartment(DepartmentRequestDTO request)
        {
            Department degree = DepartmentDTOMapper.DepartmentDTOToEntityMapper(request);
            degree.CreatedAt = DateTime.Now;
            _degree.Add(degree);
            _degree.Save();
            return degree;
        }
        public List<DepartmentResponseDTO> GetAllDepartment()
        {
            List<Department> list = _degree.GetAll().ToList();
            return DepartmentDTOMapper.EntitiesToDepartmentDTOs(list);
        }
        public bool RemoveDepartment(int? id)
        {
            Department degree = _degree.Get(ans => ans.Id == id);
            _degree.Remove(degree);
            _degree.Save();
            return true;
        }
    }
}
