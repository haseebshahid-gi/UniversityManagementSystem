namespace UniversityManagementSystem.Models
{
    public class SubjectType : BaseModel
    {
        public string SubjectTypeName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public List<CourseScheme> CourseSchemes { get; set; }
    }
}
