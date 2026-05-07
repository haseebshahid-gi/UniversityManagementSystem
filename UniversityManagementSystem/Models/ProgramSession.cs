using UniversityManagementSystem.Models.OBE;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Models
{
    public class ProgramSession : BaseModel
    {
        public string ProgramSessionName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public List<CourseScheme> CourseSchemes { get; set; }
        public List<UserTypeAloc> UserTypeAlocs { get; set; }
        public List<CLOToSubject> CLOToSubjects { get; set; }
    }
}
