using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class PLOServices
    {
        private readonly IPLO _plo;
        public PLOServices(IPLO learn)
        {
            _plo = learn;
        }
        public PLO AddPLO(PLORequestDTO request)
        {
            PLO level = PLODTOMapper.PLODTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _plo.Add(level);
            _plo.Save();
            return level;
        }
        public List<PLOResponseDTO> GetAllPLO()
        {
            List<PLO> learnings = _plo.GetAll().ToList();
            return PLODTOMapper.EntitiesToPLODTOs(learnings);
        }
        public bool RemovePLO(int? id)
        {
            PLO levels = _plo.Get(ans => ans.Id == id);
            _plo.Remove(levels);
            _plo.Save();
            return true;
        }
    }
}
