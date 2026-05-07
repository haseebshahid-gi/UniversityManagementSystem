using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class FacultyCampusDTOMapper
    {
        public static FacultyCampus FacultyCampusDTOToEntityMapper(FacultyCampusRequestDTO dto)
        {
            FacultyCampus entity = new FacultyCampus();
            entity.FacultyID = dto.FacultyID;
            entity.CampusID = dto.CampusID;
            entity.IsActive = true;
            return entity;
        }

        public static FacultyCampus FacultyCampusDTOToEntityMapper(FacultyCampus entity, FacultyCampusRequestDTO dto)
        {
            entity.FacultyID = dto.FacultyID;
            entity.CampusID = dto.CampusID;
            entity.UpdatedAt = DateTime.Now;
            return entity;
        }

        public static FacultyCampusResponseDTO EntityToFacultyCampusDTO(FacultyCampus entity)
        {
            FacultyCampusResponseDTO response = new FacultyCampusResponseDTO();
            response.Id = entity.Id;
            response.FacultyID = entity.FacultyID;
            response.CampusID = entity.CampusID;
            response.CreatedAt = DateTime.Now;
            response.UpdatedAt = DateTime.Now;
            response.IsActive = entity.IsActive;
            response.GlobalId = entity.GlobalId;
            return response;
        }

        public static List<FacultyCampusResponseDTO> EntitiesToFacultyCampusDTOs(List<FacultyCampus> entities)
        {
            List<FacultyCampusResponseDTO> responseList = new List<FacultyCampusResponseDTO>();
            foreach (FacultyCampus entity in entities)
            {
                responseList.Add(EntityToFacultyCampusDTO(entity));
            }
            return responseList;
        }
    }
}
