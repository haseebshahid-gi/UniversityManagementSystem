using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOMappers.OBEDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class PEOServices
    {
        private readonly IPEO _peo;
        public PEOServices(IPEO learn)
        {
            _peo = learn;
        }
        public PEO AddPEO(PEORequestDTO request)
        {
            PEO level = PEODTOMapper.PEODTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _peo.Add(level);
            _peo.Save();
            return level;
        }
        public List<PEOResponseDTO> GetAllPEO()
        {
            List<PEO> learnings = _peo.GetAll().ToList();
            return PEODTOMapper.EntitiesToPEODTOs(learnings);
        }
        public bool RemovePEO(int? id)
        {
            PEO levels = _peo.Get(ans => ans.Id == id);
            _peo.Remove(levels);
            _peo.Save();
            return true;
        }
    }
}
