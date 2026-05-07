using UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOMappers.OBEDTOMappers
{
    public class LearningTypeDTOMappers
    {
        public static LearningType LearningTypeDTOToEntityMapper(LearningTypeRequest request)
        {
            LearningType learningLevel = new LearningType();
            learningLevel.LearningTypeName = request.LearningTypeName;
            learningLevel.Description = request.Description;
            learningLevel.Code = request.Code;
            learningLevel.IsActive = true;
            return learningLevel;
        }
        public static LearningType LearningTypeDTOToEditEntityMapper(LearningTypeRequest request, LearningType level)
        {
            level.LearningTypeName = request.LearningTypeName;
            level.Description = request.Description;
            level.Code = request.Code;
            level.UpdatedAt = DateTime.Now;
            return level;
        }
        public static LearningTypeResponseDTO EntitytoLearningTypeDTO(LearningType level)
        {
            LearningTypeResponseDTO response = new LearningTypeResponseDTO();
            response.Id = level.Id;
            response.LearningTypeName = level.LearningTypeName;
            response.Description = level.Description;
            response.Code = level.Code;
            response.IsActive = level.IsActive;
            response.UpdatedAt = DateTime.Now;
            response.CreatedAt = DateTime.Now;
            response.GlobalId = level.GlobalId;
            return response;
        }
        public static List<LearningTypeResponseDTO> EntitiesToLearningTypeDTOs(List<LearningType> level)
        {
            List<LearningTypeResponseDTO> responses = new List<LearningTypeResponseDTO>();
            foreach (LearningType levels in level)
            {
                LearningTypeResponseDTO response = EntitytoLearningTypeDTO(levels);
                responses.Add(response);
            }
            return responses;
        }
    }
}
