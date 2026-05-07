using UniversityManagementSystem.DTOMappers.OBEDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Services.OBEServices
{
    public class LearningLevelServices
    {
        private readonly ILearningLevel _learning;
        public LearningLevelServices(ILearningLevel learning)
        {
            _learning = learning;
        }
        public LearningLevel AddLearningLevel(LearningLevelRequestDTO request)
        {
            LearningLevel level=LearningLevelDTOMappers.LearningLevelDTOToEntityMapper(request);
            level.CreatedAt=DateTime.Now;
            _learning.Add(level);
            _learning.Save();
            return level;
        }
        public List<LearningLevelResponseDTO> GetAll()
        {
            List<LearningLevel> learnings = _learning.GetAll().ToList();
            return LearningLevelDTOMappers.EntitiesToLearningLevelDTOs(learnings);
        }
        public bool RemoveLearningLevel(int? id)
        {
            LearningLevel levels = _learning.Get(ans => ans.Id == id);
            _learning.Remove(levels);
            _learning.Save();
            return true;
        }
    }
}
