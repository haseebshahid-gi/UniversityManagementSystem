namespace UniversityManagementSystem.Models.OBE
{
    public class PEO:BaseModel
    {
        public string PEOName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public int DegreeProgramId { get; set; }
        public DegreeProgram DegreeProgram { get; set; }
        public List<PEOToPLO> PEOToPLOs { get; set; }
    }
}
