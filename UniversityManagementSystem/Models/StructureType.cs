namespace UniversityManagementSystem.Models
{
    public class StructureType:BaseModel
    {
        public string StructureTypeName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public List<StructureUnit> SructureUnit { get; set; }
    }
}
