namespace UniversityManagementSystem.Models.OBE
{
    public class LearningLevel:BaseModel
    {
        public string LearningLevelName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public List<CLO> Clos {  get; set; }
    }
}
