using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class PLOToCLOServices
    {
        private readonly IPLOToCLO _mixed;
        public PLOToCLOServices(IPLOToCLO learn)
        {
            _mixed = learn;
        }
        public PLOToCLO AddPLOToCLO(PLOToCLORequestDTO request)
        {
            PLOToCLO level = PLOToCLODTOMapper.PLOToCLODTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _mixed.Add(level);
            _mixed.Save();
            return level;
        }
        public List<PLOToCLOResponseDTO> GetAllPLOToCLO()
        {
            List<PLOToCLO> learnings = _mixed.GetAll().ToList();
            return PLOToCLODTOMapper.EntitiesToPLOToCLODTOs(learnings);
        }
        public bool RemovePLOToCLO(int? id)
        {
            PLOToCLO levels = _mixed.Get(ans => ans.Id == id);
            _mixed.Remove(levels);
            _mixed.Save();
            return true;
        }
    }
}
