namespace UniversityManagementSystem.Models
{
    public class StructureUnit : BaseModel
    {
        public string StructureUnitName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public string Level { get; set; }
        public int StructureTypeId { get; set; }
        public StructureType StructureType { get; set; }
        public List<StructureDesignation> StructureDesignations { get; set; }
    }
}
