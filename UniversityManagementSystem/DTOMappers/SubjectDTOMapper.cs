using System.Runtime.Intrinsics.X86;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class SubjectDTOMapper
    {
        public static Subject SubjectDTOToEntityMapper(SubjectRequestDTO subjectRequestDTO)
        {
            Subject subject = new Subject();
            subject.SubjectName = subjectRequestDTO.SubjectName;
            subject.Description = subjectRequestDTO.Description;
            subject.Code = subjectRequestDTO.Code;
            subject.IsActive = true;
            return subject;
        }
        public static Subject SubjectDTOToEditEntityMapper(SubjectRequestDTO subjectRequestDTO, Subject subject)
        {
            subject.SubjectName = subjectRequestDTO.SubjectName;
            subject.Description = subjectRequestDTO.Description;
            subject.Code = subjectRequestDTO.Code;
            subject.UpdatedAt = DateTime.Now;
            return subject;
        }
        public static SubjectResponseDTO EntityToSubjectDTO(Subject subject)
        {
            SubjectResponseDTO subjectResponseDTO = new SubjectResponseDTO();
            subjectResponseDTO.Id = subject.Id;
            subjectResponseDTO.SubjectName = subject.SubjectName;
            subjectResponseDTO.Description = subject.Description;
            subjectResponseDTO.Code = subject.Code;
            subjectResponseDTO.IsActive = subject.IsActive;
            subjectResponseDTO.CreatedAt = DateTime.Now;
            subjectResponseDTO.UpdatedAt = DateTime.Now;
            subjectResponseDTO.GlobalId = subject.GlobalId;
            return subjectResponseDTO;
        }
        public static List<SubjectResponseDTO> EntitiesToSubjectDTOs(List<Subject> subjects)
        {
            List<SubjectResponseDTO> subjectResponses = new List<SubjectResponseDTO>();
            foreach (Subject subject in subjects)
            {
                SubjectResponseDTO facultyResponse = EntityToSubjectDTO(subject);
                subjectResponses.Add(facultyResponse);
            }
            return subjectResponses;
        }
    }
}
