namespace UniversityManagementSystem.Models.OBE
{
    public class PLO:BaseModel
    {
        public string PLOName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public int DegreeProgramId { get; set; }
        public DegreeProgram DegreeProgram { get; set; }
        public List<PEOToPLO> PEOsToPLOs { get; set; }
        public List<PLOToCLO> PLOsToCLOs { get; set; }

    }
}
