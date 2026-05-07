namespace UniversityManagementSystem.Models.OBE
{
    public class PEOToPLO:BaseModel
    {
        public int PEOId { get; set; }
        public PEO PEO { get; set; }
        public int PLOId { get; set; }
        public PLO PLO { get; set; }
        public string Weightage { get; set; }
    }
}
