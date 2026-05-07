namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class CourseSchemeResponseDTO:BaseResponseDTO
    {
        public int SubjectId { get; set; }
        public int SubjectTypeId { set; get; }
        public int CreditHours { get; set; }
        public int SemesterId { get; set; }
        public int DegreeProgramId { get; set; }
        public int ProgramSessionId { get; set; }
    }
}
