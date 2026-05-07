namespace UniversityManagementSystem.Models
{
    public class Institute:BaseModel
    {
        public string InstituteName { get; set; }
        public string Description { get; set; }
        public DateTime EstablishedIn { get; set; }
        public int Code { get; set; }
        public int FacultyCampusID { get; set; }
        public FacultyCampus FacultyCampus { get; set; }
        public List<Department> Departments { get; set; }
        
    }
}
