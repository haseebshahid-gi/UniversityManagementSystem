using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class DegreeLevelDTOMappers
    {
        public static DegreeLevel DegreeLevelDTOToEntityMapper(DegreeLevelRequestDTO degreeLevelRequestDTO)
        {
            DegreeLevel degreeLevel = new DegreeLevel();
            degreeLevel.DegreeLevelName = degreeLevelRequestDTO.DegreeLevelName;
            degreeLevel.Description = degreeLevelRequestDTO.Description;
            degreeLevel.Code = degreeLevelRequestDTO.Code;
            degreeLevel.Level = degreeLevelRequestDTO.Level;
            degreeLevel.IsActive=true;
            return degreeLevel;
        }
        public static DegreeLevel DegreeLevelDTOToEditEntityMapper(DegreeLevelRequestDTO degreeLevelRequestDTO, DegreeLevel degreeLevel)
        {
            degreeLevel.DegreeLevelName=degreeLevelRequestDTO.DegreeLevelName;
            degreeLevel.Description=degreeLevelRequestDTO.Description;
            degreeLevel.Code=degreeLevelRequestDTO.Code;
            degreeLevel.Level = degreeLevelRequestDTO.Level;
            degreeLevel.UpdatedAt=DateTime.Now;
            return degreeLevel;
        }
        public static DegreeLevelResponseDTO EntityToDegreeLevelDTO(DegreeLevel degreeLevel)
        {
            DegreeLevelResponseDTO degree=new DegreeLevelResponseDTO();
            degree.Id=degreeLevel.Id;
            degree.DegreeLevelName= degreeLevel.DegreeLevelName;
            degree.Description=degreeLevel.Description;
            degree.Code=degreeLevel.Code;
            degree.Level = degreeLevel.Level;
            degree.IsActive=degreeLevel.IsActive;
            degree.UpdatedAt = DateTime.Now;
            degree.CreatedAt=DateTime.Now;
            degree.GlobalId=degreeLevel.GlobalId;
            return degree;
        }
        public static List<DegreeLevelResponseDTO> EntitiesToDegreeLevelDTOs(List<DegreeLevel> degreeLevels)
        {
            List<DegreeLevelResponseDTO> degreeLevelResponseDTOs= new List<DegreeLevelResponseDTO>();
            foreach (DegreeLevel degreeLevel in degreeLevels)
            {
                DegreeLevelResponseDTO degreeLevelResponseDTO = EntityToDegreeLevelDTO(degreeLevel);
                degreeLevelResponseDTOs.Add(degreeLevelResponseDTO);
            }
            return degreeLevelResponseDTOs;
        }
    }
}
