using Microsoft.Identity.Client;

namespace UniversityManagementSystem.Models
{
    public class Semester : BaseModel
    {
        public string SemesterName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public List<CourseScheme> CourseScheme { get; set; }
    }
}
