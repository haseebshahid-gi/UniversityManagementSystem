using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class CLOServices
    {
        private readonly ICLO _clo;
        public CLOServices(ICLO learn)
        {
            _clo = learn;
        }
        public CLO AddCLO(CLORequestDTO request)
        {
            CLO level = CLODTOMapper.CLODTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _clo.Add(level);
            _clo.Save();
            return level;
        }
        public List<CLOResponseDTO> GetAllCLO()
        {
            List<CLO> learnings = _clo.GetAll().ToList();
            return CLODTOMapper.EntitiesToCLODTOs(learnings);
        }
        public bool RemoveCLO(int? id)
        {
            CLO levels = _clo.Get(ans => ans.Id == id);
            _clo.Remove(levels);
            _clo.Save();
            return true;
        }
    }
}
