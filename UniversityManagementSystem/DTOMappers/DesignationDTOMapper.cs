using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class DesignationDTOMapper
    {
        public static Designation DesignationDTOToEntityMapper(DesignationRequestDTO designationDTO)
        {
            Designation designation = new Designation();
            designation.DesignationName = designationDTO.Name;
            designation.Description = designationDTO.Description;
            designation.Code = designationDTO.Code;
            designation.IsActive = true;
            return designation;
        }
        public static Designation DesignationDTOToEditEntityMapper(DesignationRequestDTO designationDTO, Designation designation)
        {
            designation.DesignationName = designationDTO.Name;
            designation.Description = designationDTO.Description;
            designation.Code = designationDTO.Code;
            designation.UpdatedAt = DateTime.Now;
            return designation;
        }
        public static DesignationResponseDTO EntityToDesignationDTO(Designation designation)
        {
            DesignationResponseDTO designationResponseDTO = new DesignationResponseDTO();
            designationResponseDTO.Id = designation.Id;
            designationResponseDTO.Name = designation.DesignationName;
            designationResponseDTO.Description = designation.Description;
            designationResponseDTO.Code = designation.Code;
            designationResponseDTO.IsActive = designation.IsActive;
            designationResponseDTO.CreatedAt = DateTime.Now;
            designationResponseDTO .UpdatedAt = DateTime.Now;
            designationResponseDTO.GlobalId = designation.GlobalId;
            return designationResponseDTO;
        }
        public static List<DesignationResponseDTO> EntitiesToDesignationDTOs(List<Designation> designations)
        {
            List<DesignationResponseDTO> designationResponses = new List<DesignationResponseDTO>();
            foreach (Designation designation in designations)
            {
                DesignationResponseDTO designationResponse = EntityToDesignationDTO(designation);
                designationResponses.Add(designationResponse);
            }
            return designationResponses;
        }
    }
}