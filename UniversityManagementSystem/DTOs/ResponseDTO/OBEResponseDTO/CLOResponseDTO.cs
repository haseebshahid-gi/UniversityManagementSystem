namespace UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO
{
    public class CLOResponseDTO:BaseResponseDTO
    {
        public string CLOName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public int LearningTypeId { get; set; }
        public int LearningLevelId { get; set; }
    }
}
