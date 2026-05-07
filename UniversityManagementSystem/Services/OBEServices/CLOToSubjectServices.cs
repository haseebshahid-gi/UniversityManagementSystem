using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class CLOToSubjectServices
    {
        private readonly ICLOToSubject _subject;
        public CLOToSubjectServices(ICLOToSubject learn)
        {
            _subject = learn;
        }
        public CLOToSubject AddCLOToSubject(CLOToSubjectRequestDTO request)
        {
            CLOToSubject level = CLOToSubjectDTOMapper.CLOToSubjectDTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _subject.Add(level);
            _subject.Save();
            return level;
        }
        public List<CLOToSubjectResponseDTO> GetAllCLOToSubject()
        {
            List<CLOToSubject> learnings = _subject.GetAll().ToList();
            return CLOToSubjectDTOMapper.EntitiesToCLOToSubjectDTOs(learnings);
        }
        public bool RemoveCLOToSubject(int? id)
        {
            CLOToSubject levels = _subject.Get(ans => ans.Id == id);
            _subject.Remove(levels);
            _subject.Save();
            return true;
        }
    }
}
