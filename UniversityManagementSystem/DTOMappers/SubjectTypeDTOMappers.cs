using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class SubjectTypeDTOMappers
    {
        public static SubjectType SubjectTypeDTOToEntityMapper(SubjectTypeRequestDTO subjectRequestDTO)
        {
            SubjectType subject = new SubjectType();
            subject.SubjectTypeName = subjectRequestDTO.SubjectTypeName;
            subject.Description = subjectRequestDTO.Description;
            subject.Code = subjectRequestDTO.Code;
            subject.IsActive = true;
            return subject;
        }
        public static SubjectType SubjectTypeDTOToEditEntityMapper(SubjectTypeRequestDTO subjectRequestDTO, SubjectType subject)
        {
            subject.SubjectTypeName = subjectRequestDTO.SubjectTypeName;
            subject.Description = subjectRequestDTO.Description;
            subject.Code = subjectRequestDTO.Code;
            subject.UpdatedAt = DateTime.Now;
            return subject;
        }
        public static SubjectTypeResponseDTO EntityToSubjectTypeDTO(SubjectType subject)
        {
            SubjectTypeResponseDTO subjectResponseDTO = new SubjectTypeResponseDTO();
            subjectResponseDTO.Id = subject.Id;
            subjectResponseDTO.SubjectTypeName = subject.SubjectTypeName;
            subjectResponseDTO.Description = subject.Description;
            subjectResponseDTO.Code = subject.Code;
            subjectResponseDTO.IsActive = subject.IsActive;
            subjectResponseDTO.CreatedAt = DateTime.Now;
            subjectResponseDTO.UpdatedAt = DateTime.Now;
            subjectResponseDTO.GlobalId = subject.GlobalId;
            return subjectResponseDTO;
        }
        public static List<SubjectTypeResponseDTO> EntitiesToSubjectTypeDTOs(List<SubjectType> subjects)
        {
            List<SubjectTypeResponseDTO> subjectResponses = new List<SubjectTypeResponseDTO>();
            foreach (SubjectType subject in subjects)
            {
                SubjectTypeResponseDTO facultyResponse = EntityToSubjectTypeDTO(subject);
                subjectResponses.Add(facultyResponse);
            }
            return subjectResponses;
        }
    }
}
