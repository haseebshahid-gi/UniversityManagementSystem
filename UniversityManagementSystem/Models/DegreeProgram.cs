using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Models
{
    public class DegreeProgram:BaseModel
    {
        public string DegreeProgramName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public int DegreeLevelId { get; set; }
        public int DepartmentId { get; set; }
        public DegreeLevel DegreeLevel { get; set; }
        public Department Department { get; set; }
        public List<CourseScheme> CourseSchemes { get; set; }
        public List<PEO> pEOs { get; set; }
        public List<PLO> pLOs { get; set; }
    }
}
