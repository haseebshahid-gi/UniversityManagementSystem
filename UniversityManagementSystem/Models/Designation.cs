namespace UniversityManagementSystem.Models
{
    public class Designation:BaseModel
    {
        public string DesignationName { get; set; }
        public string Description { get; set; }  
        public int Code { get; set; }
        public List<StructureDesignation> StructureDesignations { get; set; }
    }
}
