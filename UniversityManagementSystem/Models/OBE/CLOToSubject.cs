namespace UniversityManagementSystem.Models.OBE
{
    public class CLOToSubject:BaseModel
    {
        public int CLOId { get; set; }
        public CLO CLO { get; set; }
        public int CourseSchemeId { get; set; }
        public CourseScheme CourseScheme { get; set; }
        public int ProgramSessionId { get; set; }
        public ProgramSession ProgramSession { get; set; }
    }
}
