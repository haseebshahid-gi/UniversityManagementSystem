namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class DegreeLevelResponseDTO:BaseResponseDTO
    {
        public string DegreeLevelName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public string Level { get; set; }
    }
}
