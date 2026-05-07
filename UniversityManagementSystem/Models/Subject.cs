namespace UniversityManagementSystem.Models
{
    public class Subject:BaseModel
    {
        public string SubjectName { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public List<CourseScheme> CourseSchemes { get; set; }
    }
}
