using System.Data.SqlTypes;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class FacultyDTOMapper
    {
        public static Faculty FacultyDTOToEntityMapper(FacultyRequestDTO facultyRequestDTO)
        {
            Faculty faculty = new Faculty();
            faculty.FacultyName=facultyRequestDTO.FacutyName;
            faculty.Description=facultyRequestDTO.Description;
            faculty.EstablishedIn = facultyRequestDTO.EstablishedIn;
            faculty.Code = facultyRequestDTO.Code;
            faculty.IsActive = true;
            return faculty;
        }
        public static Faculty FacultyDTOToEditEntityMapper(FacultyRequestDTO facultyRequestDTO, Faculty faculty)
        {
            faculty.FacultyName = facultyRequestDTO.FacutyName;
            faculty.Description = facultyRequestDTO.Description;
            faculty.EstablishedIn = facultyRequestDTO.EstablishedIn;
            faculty.Code = facultyRequestDTO.Code;
            faculty.UpdatedAt = DateTime.Now;
            return faculty;
        }
        public static FacultyResponseDTO EntityToFacultyDTO(Faculty faculty)
        {
            FacultyResponseDTO facultyResponseDTO = new FacultyResponseDTO();
            facultyResponseDTO.Id=faculty.Id;
            facultyResponseDTO.FacutyName = faculty.FacultyName;
            facultyResponseDTO.Description = faculty.Description;
            facultyResponseDTO.EstablishedIn = faculty.EstablishedIn;
            facultyResponseDTO.Code = faculty.Code;
            facultyResponseDTO.IsActive=faculty.IsActive;
            facultyResponseDTO.CreatedAt = DateTime.Now;
            facultyResponseDTO.UpdatedAt = DateTime.Now;
            facultyResponseDTO.GlobalId = faculty.GlobalId;
            return facultyResponseDTO;
        }
        public static List<FacultyResponseDTO> EntitiesToFacultyDTOs(List<Faculty> facultys)
        {
            List<FacultyResponseDTO> facultyResponses = new List<FacultyResponseDTO>();
            foreach (Faculty faculty in facultys)
            {
                FacultyResponseDTO facultyResponse = EntityToFacultyDTO(faculty);
                facultyResponses.Add(facultyResponse);
            }
            return facultyResponses;
        }
    }
}
