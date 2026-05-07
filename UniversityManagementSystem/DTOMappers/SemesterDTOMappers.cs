using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class SemesterDTOMappers
    {
        public static Semester SemesterDTOToEntityMapper(SemesterRequestDTO requestDTO)
        {
            Semester roomType = new Semester();
            roomType.SemesterName = requestDTO.SemesterName;
            roomType.Description = requestDTO.Description;
            roomType.Code = requestDTO.Code;
            roomType.IsActive = true;
            return roomType;
        }
        public static Semester SemesterDTOToEditEntityMapper(SemesterRequestDTO requestDTO, Semester semester)
        {
            semester.SemesterName = requestDTO.SemesterName;
            semester.Description = requestDTO.Description;
            semester.Code = requestDTO.Code;
            semester.UpdatedAt = DateTime.Now;
            return semester;
        }
        public static SemesterResponseDTO EntityToSemesterDTO(Semester semesters)
        {
            SemesterResponseDTO semester = new SemesterResponseDTO();
            semester.SemesterName = semesters.SemesterName;
            semester.Description = semesters.Description;
            semester.Code = semesters.Code;
            semester.IsActive = semesters.IsActive;
            semester.UpdatedAt = DateTime.Now;
            semester.CreatedAt = DateTime.Now;
            semester.GlobalId = semesters.GlobalId;
            return semester;
        }
        public static List<SemesterResponseDTO> EntitiesToSemesterDTOs(List<Semester> semesters)
        {
            List<SemesterResponseDTO> responses = new List<SemesterResponseDTO> ();
            foreach (Semester semester in semesters)
            {
                SemesterResponseDTO response = EntityToSemesterDTO(semester);
                responses.Add(response);
            }
            return responses;
        }
    }
}
