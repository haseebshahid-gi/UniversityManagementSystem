using UniversityManagementSystem.DTOMappers.OBEDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class LearninTypeServices
    {
        private readonly ILearningType _learn;
        public LearninTypeServices(ILearningType learn)
        {
            _learn = learn;
        }
        public LearningType AddLearningType(LearningTypeRequest request)
        {
            LearningType level = LearningTypeDTOMappers.LearningTypeDTOToEntityMapper(request);
            level.CreatedAt = DateTime.Now;
            _learn.Add(level);
            _learn.Save();
            return level;
        }
        public List<LearningTypeResponseDTO> GetAll()
        {
            List<LearningType> learnings = _learn.GetAll().ToList();
            return LearningTypeDTOMappers.EntitiesToLearningTypeDTOs(learnings);
        }
        public bool RemoveLearningType(int? id)
        {
            LearningType levels = _learn.Get(ans => ans.Id == id);
            _learn.Remove(levels);
            _learn.Save();
            return true;
        }
    }
}
