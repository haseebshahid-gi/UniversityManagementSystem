namespace UniversityManagementSystem.Models
{
    public class FacultyCampus:BaseModel
    {
        public int FacultyID { get; set; }
        public int CampusID { get; set; }
        public Faculty Faculty { get; set; }
        public Campus Campus { get; set; }
        public List<Institute> InstituteList { get; set; }
    }
}
