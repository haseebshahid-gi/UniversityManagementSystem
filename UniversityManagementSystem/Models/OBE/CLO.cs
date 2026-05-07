namespace UniversityManagementSystem.Models.OBE
{
    public class CLO:BaseModel
    {
        public string CLOName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public LearningType LearningType { get; set; }
        public int LearningTypeId { get; set; }
        public LearningLevel LearningLevel { get; set; }

        public int LearningLevelId { get; set; }
        public List<PLOToCLO> PLOToCLOs { get; set; }
        public List<CLOToSubject> CLOToSubjects { get; set; }
    }
}
