using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class SubjectTypeServices
    {
        private readonly ISubjectType _subjectType;
        public SubjectTypeServices(ISubjectType subjectType)
        {
            _subjectType = subjectType;
        }
        public SubjectType AddSubjectType(SubjectTypeRequestDTO request)
        {
            SubjectType subjectType=SubjectTypeDTOMappers.SubjectTypeDTOToEntityMapper(request);
            subjectType.CreatedAt=DateTime.Now;
            _subjectType.Add(subjectType);
            _subjectType.Save();
            return subjectType;
        }
        public List<SubjectTypeResponseDTO> GetAllSubjectType()
        {
            List<SubjectType> list=_subjectType.GetAll().ToList();
            return SubjectTypeDTOMappers.EntitiesToSubjectTypeDTOs(list);
        }
        public bool RemoveSubjectType(int? id)
        {
            SubjectType subjectType = _subjectType.Get(ans => ans.Id == id);
            _subjectType.Remove(subjectType);
            _subjectType.Save();
            return true;
        }
    }
}
