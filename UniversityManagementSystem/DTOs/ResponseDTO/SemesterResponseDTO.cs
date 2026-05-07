namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class SemesterResponseDTO:BaseResponseDTO
    {
        public string SemesterName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
    }
}
