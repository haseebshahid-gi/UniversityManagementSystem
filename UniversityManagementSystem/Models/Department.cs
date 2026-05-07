using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Models
{
    public class Department:BaseModel
    {
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public DateTime EstablishedIn { get; set; }
        public int Code { get; set; }
        public int InstituteID { get; set; }
        public Institute Institute { get; set; }
        public List<DegreeProgram> DegreePrograms { get; set; }
        public List<UserTypeAloc> UserTypeAlocs { get; set; }
    }
}
