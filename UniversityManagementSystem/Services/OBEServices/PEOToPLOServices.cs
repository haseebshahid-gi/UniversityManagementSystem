using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class PEOToPLOServices
    {
        private readonly IPEOToPLO _mix;
        public PEOToPLOServices(IPEOToPLO learn)
        {
            _mix = learn;
        }
        public PEOToPLO AddPEOToPLO(PEOToPLORequestDTO request)
        {
            PEOToPLO level = PEOToPLODTOMapper.PEOToPLODTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _mix.Add(level);
            _mix.Save();
            return level;
        }
        public List<PEOToPLOResponseDTO> GetAllPEOToPLO()
        {
            List<PEOToPLO> learnings = _mix.GetAll().ToList();
            return PEOToPLODTOMapper.EntitiesToPEOToPLODTOs(learnings);
        }
        public bool RemovePEOToPLO(int? id)
        {
            PEOToPLO levels = _mix.Get(ans => ans.Id == id);
            _mix.Remove(levels);
            _mix.Save();
            return true;
        }
    }
}
