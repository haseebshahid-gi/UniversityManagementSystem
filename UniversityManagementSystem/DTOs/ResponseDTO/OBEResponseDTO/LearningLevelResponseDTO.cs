namespace UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO
{
    public class LearningLevelResponseDTO:BaseResponseDTO
    {
        public int LearningLevel { get; set; }
        public string LearningLevelName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }
}
