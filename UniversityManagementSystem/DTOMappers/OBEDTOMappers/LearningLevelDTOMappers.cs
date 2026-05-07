using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Models.OBE;
using UniversityManagementSystem.Repositories.OBERepositories;

namespace UniversityManagementSystem.DTOMappers.OBEDTOMappers
{
    public class LearningLevelDTOMappers
    {
        public static LearningLevel LearningLevelDTOToEntityMapper(LearningLevelRequestDTO request)
        {
            LearningLevel learningLevel = new LearningLevel();
            learningLevel.LearningLevelName = request.LearningLevelName;
            learningLevel.Description = request.Description;
            learningLevel.Code = request.Code;
            learningLevel.IsActive = true;
            return learningLevel;
        }
        public static LearningLevel LearningLevelDTOToEditEntityMapper(LearningLevelRequestDTO request, LearningLevel level)
        {
            level.LearningLevelName=request.LearningLevelName;
            level.Description = request.Description;
            level.Code = request.Code;
            level.UpdatedAt = DateTime.Now;
            return level;
        }
        public static LearningLevelResponseDTO EntitytoLearningLevelDTO(LearningLevel level)
        {
            LearningLevelResponseDTO response = new LearningLevelResponseDTO();
            response.Id = level.Id;
            response.LearningLevelName = level.LearningLevelName;
            response.Description = level.Description;
            response.Code = level.Code;
            response.IsActive = level.IsActive;
            response.UpdatedAt = DateTime.Now;
            response.CreatedAt = DateTime.Now;
            response.GlobalId = level.GlobalId;
            return response;
        }
        public static List<LearningLevelResponseDTO> EntitiesToLearningLevelDTOs(List<LearningLevel> level)
        {
            List<LearningLevelResponseDTO> responses = new List<LearningLevelResponseDTO>();
            foreach(LearningLevel levels in level)
            {
                LearningLevelResponseDTO response=EntitytoLearningLevelDTO(levels);
                responses.Add(response);
            }
            return responses;
        }
    }
}
