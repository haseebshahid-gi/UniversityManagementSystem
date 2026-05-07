using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class StructureTypeServices
    {
        private readonly IStructureType _structureType;
        public StructureTypeServices(IStructureType ststructureType)
        {
            _structureType = ststructureType;
        }
        public StructureType AddStructureType(StructureTypeRequestDTO request)
        {
            StructureType structureType = StructureTypeDTOMappers.StructureTypeDTOToEntityMapper(request);
            structureType.CreatedAt = DateTime.Now;
            _structureType.Add(structureType);
            _structureType.Save();
            return structureType;
        }
        public List<StructureTypeResponseDTO> GetAllStructureType()
        {
            List<StructureType> list = _structureType.GetAll().ToList();
            return StructureTypeDTOMappers.EntitiesToStructureTypeDTOs(list);
        }
        public bool RemoveStructureType(int? id)
        {
            StructureType subjectType = _structureType.Get(ans => ans.Id == id);
            _structureType.Remove(subjectType);
            _structureType.Save();
            return true;
        }
    }
}
