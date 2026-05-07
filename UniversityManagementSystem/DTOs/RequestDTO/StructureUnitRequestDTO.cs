namespace UniversityManagementSystem.DTOs.RequestDTO
{
    public class StructureUnitRequestDTO
    {
        public int Id { get; set; }
        public string StructureUnitName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public string Level { get; set; }
        public int StructureTypeId { get; set; }
    }
}
