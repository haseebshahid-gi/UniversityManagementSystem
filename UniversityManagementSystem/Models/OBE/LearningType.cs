namespace UniversityManagementSystem.Models.OBE
{
    public class LearningType:BaseModel
    {
        public string LearningTypeName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public List<CLO> CLOs { get; set; }
    }
}
