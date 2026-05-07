using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class StructureUnitServices
    {
        private readonly IStructureUnit _structureType;
        public StructureUnitServices(IStructureUnit ststructureType)
        {
            _structureType = ststructureType;
        }
        public StructureUnit AddStructureUnit(StructureUnitRequestDTO request)
        {
            StructureUnit structureType = StructureUnitDTOMapper.StructureUnitDTOToEntityMapper(request);
            structureType.CreatedAt = DateTime.Now;
            _structureType.Add(structureType);
            _structureType.Save();
            return structureType;
        }
        public List<StructureUnitResponseDTO> GetAllStructureUnit()
        {
            List<StructureUnit> list = _structureType.GetAll().ToList();
            return StructureUnitDTOMapper.EntitiesToStructureUnitDTOs(list);
        }
        public bool RemoveStructureUnit(int? id)
        {
            StructureUnit subjectType = _structureType.Get(ans => ans.Id == id);
            _structureType.Remove(subjectType);
            _structureType.Save();
            return true;
        }
    }
}
