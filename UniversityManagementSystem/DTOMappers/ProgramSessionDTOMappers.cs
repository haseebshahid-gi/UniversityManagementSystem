using Azure.Core.Pipeline;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOMappers
{
    public class ProgramSessionDTOMappers
    {
        public static ProgramSession ProgramSessionDTOToEntityMapper(ProgramSessionRequestDTO requestDTO)
        {
            ProgramSession programSession = new ProgramSession();
            programSession.ProgramSessionName = requestDTO.ProgramSessionName;
            programSession.Description=requestDTO.Description;
            programSession.Code = requestDTO.Code;
            programSession.IsActive = true;
            return programSession;
        }
        public static ProgramSession ProgramSessionDTOToEditEntityMapper(ProgramSessionRequestDTO requestDTO, ProgramSession programSession)
        {
            programSession.ProgramSessionName=requestDTO.ProgramSessionName;    
            programSession.Description=requestDTO.Description;
            programSession.Code = requestDTO.Code;
            programSession.UpdatedAt=DateTime.Now;
            return programSession;
        }
        public static ProgramSessionResponseDTO EntityToProgramSessionDTO(ProgramSession programSession)
        {
            ProgramSessionResponseDTO _programSession= new ProgramSessionResponseDTO();
            _programSession.Id = programSession.Id;
            _programSession.ProgramSessionName = programSession.ProgramSessionName;
            _programSession.Description = programSession.Description;
            _programSession.Code = programSession.Code;
            _programSession.IsActive = programSession.IsActive;
            _programSession.UpdatedAt = DateTime.Now;
            _programSession.CreatedAt=DateTime.Now;
            _programSession.GlobalId=programSession.GlobalId;
            return _programSession;
        }
        public static List<ProgramSessionResponseDTO> EntitiesToProgramSessionDTOs(List<ProgramSession> programs)
        {
            List<ProgramSessionResponseDTO> responses = new List<ProgramSessionResponseDTO>();
            foreach (ProgramSession program in programs)
            {
                ProgramSessionResponseDTO response = EntityToProgramSessionDTO(program);
                responses.Add(response);
            }
            return responses;
        }
    }
}
