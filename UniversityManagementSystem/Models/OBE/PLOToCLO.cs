namespace UniversityManagementSystem.Models.OBE
{
    public class PLOToCLO:BaseModel
    {
       public int PLOId { get; set; }
        public PLO PLO { get; set; }
        public int CLOId { get; set; }
        public CLO CLO { get; set; }
        public string Weightage { get; set; }
    }
}
