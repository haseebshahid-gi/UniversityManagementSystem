using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class StructureTypeDTOMappers
    {
        public static StructureType StructureTypeDTOToEntityMapper(StructureTypeRequestDTO requestDTO)
        {
            StructureType structureType = new StructureType();
            structureType.StructureTypeName = requestDTO.StructureTypeName;
            structureType.Description = requestDTO.Description;
            structureType.Code = requestDTO.Code;
            structureType.IsActive = true;
            return structureType;
        }
        public static StructureType StructureTypeDTOToEditEntityMapper(StructureTypeRequestDTO requestDTO, StructureType structure)
        {
           structure.StructureTypeName = requestDTO.StructureTypeName;
           structure.Description = requestDTO.Description;
           structure.Code = requestDTO.Code;
           structure.UpdatedAt = DateTime.Now;
            return structure;
        }
        public static StructureTypeResponseDTO EntityToStructureTypeDTO(StructureType structure)
        {
            StructureTypeResponseDTO structures = new StructureTypeResponseDTO();
           structures.StructureTypeName = structure.StructureTypeName;
           structures.Description = structure.Description;
           structures.Code = structure.Code;
           structures.IsActive = structure.IsActive;
           structures.UpdatedAt = DateTime.Now;
           structures.CreatedAt = DateTime.Now;
           structures.GlobalId = structure.GlobalId;
            return structures;
        }
        public static List<StructureTypeResponseDTO> EntitiesToStructureTypeDTOs(List<StructureType> structures)
        {
            List<StructureTypeResponseDTO> responses = new List<StructureTypeResponseDTO>();
            foreach (StructureType structure in structures)
            {
                StructureTypeResponseDTO response = EntityToStructureTypeDTO(structure);
                responses.Add(response);
            }
            return responses;
        }
    }
}
