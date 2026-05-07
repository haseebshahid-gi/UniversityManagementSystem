namespace UniversityManagementSystem.Models
{
    public class DegreeLevel:BaseModel
    {
        public string DegreeLevelName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public string Level {  get; set; }
        public List<DegreeProgram> DegreeProgram { get; set; }
    }
}
