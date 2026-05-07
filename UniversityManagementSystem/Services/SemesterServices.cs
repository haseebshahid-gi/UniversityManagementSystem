using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Repositories;

namespace UniversityManagementSystem.Services
{
    public class SemesterServices
    {
        private readonly ISemester _subject;
        public SemesterServices(ISemester subject)
        {
            _subject = subject;
        }
        public Semester AddSemester(SemesterRequestDTO request)
        {
            Semester subject = SemesterDTOMappers.SemesterDTOToEntityMapper(request);
            subject.CreatedAt = DateTime.Now;
            _subject.Add(subject);
            _subject.Save();
            return subject;
        }
        public List<SemesterResponseDTO> GetAllSemester()
        {
            List<Semester> list = _subject.GetAll().ToList();
            return SemesterDTOMappers.EntitiesToSemesterDTOs(list);
        }
        public bool RemoveSemester(int? id)
        {
            Semester subject = _subject.Get(ans => ans.Id == id);
            _subject.Remove(subject);
            _subject.Save();
            return true;
        }
    }
}
