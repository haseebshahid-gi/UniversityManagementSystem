using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class ProgramSessionServices
    {
        private readonly IProgramSession _programSession;
        public ProgramSessionServices(IProgramSession programSession)
        {
            _programSession = programSession;
        }
        public ProgramSession AddProgramSession(ProgramSessionRequestDTO request)
        {
            ProgramSession programSession = ProgramSessionDTOMappers.ProgramSessionDTOToEntityMapper(request);
            programSession.CreatedAt = DateTime.Now;
            _programSession.Add(programSession);
            _programSession.Save();
            return programSession;
        }
        public List<ProgramSessionResponseDTO> GetAllProgramSession()
        {
            List<ProgramSession> list = _programSession.GetAll().ToList();
            return ProgramSessionDTOMappers.EntitiesToProgramSessionDTOs(list);
        }
        public bool RemoveProgramSession(int? id)
        {
            ProgramSession subjectType = _programSession.Get(ans => ans.Id == id);
            _programSession.Remove(subjectType);
            _programSession.Save();
            return true;
        }
    }
}
