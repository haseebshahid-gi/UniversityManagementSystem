using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class DesignationServices
    {
        private readonly IDesignation _designation;
        public DesignationServices(IDesignation designation)
        {
            _designation = designation;
        }
        public Designation AddDesignation(DesignationRequestDTO request)
        {
            Designation designations = DesignationDTOMapper.DesignationDTOToEntityMapper(request);
            designations.CreatedAt= DateTime.Now;
            _designation.Add(designations);
            _designation.Save();
            return designations;
        }
        public List<DesignationResponseDTO> GetAllDesignation()
        {
            List<Designation> designations=_designation.GetAll().ToList();
            return DesignationDTOMapper.EntitiesToDesignationDTOs(designations);
        }
        public bool RemoveDesignation(int? id)
        {
            Designation designation=_designation.Get(ans=>ans.Id==id);
            _designation.Remove(designation);
            _designation.Save();
            return true;
        }
    }
}
