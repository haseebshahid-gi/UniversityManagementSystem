using UniversityManagementSystem.Models.OBE;
namespace UniversityManagementSystem.Models
{
    public class CourseScheme : BaseModel
    {
        public int SubjectId { get; set; }
        public int CreditHours { get; set; }
        public int SubjectTypeId {  set; get; }
        public int SemesterId { get; set; }
        public int DegreeProgramId {  get; set; }
        public int ProgramSessionId { get; set; }
        public ProgramSession ProgramSession { get; set; }
        public Subject Subject { get; set; }
        public SubjectType SubjectType { get; set; }
        public Semester Semester { get; set; }
        public DegreeProgram DegreeProgram { get; set; }
        public List<CLOToSubject> CLOToSubjects { get; set; }
    }
}