using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class SubjectServices
    {
        private readonly ISubjectRepository _subject;
        public SubjectServices(ISubjectRepository subject)
        {
            _subject = subject;
        }
        public Subject AddSubject(SubjectRequestDTO request)
        {
            Subject subject = SubjectDTOMapper.SubjectDTOToEntityMapper(request);
            subject.CreatedAt = DateTime.Now;
            _subject.Add(subject);
            _subject.Save();
            return subject;
        }
        public List<SubjectResponseDTO> GetAllSubject()
        {
            List<Subject> list = _subject.GetAll().ToList();
            return SubjectDTOMapper.EntitiesToSubjectDTOs(list);
        }
        public bool RemoveSubject(int? id)
        {
            Subject subject = _subject.Get(ans => ans.Id == id);
            _subject.Remove(subject);
            _subject.Save();
            return true;
        }
    }
}
