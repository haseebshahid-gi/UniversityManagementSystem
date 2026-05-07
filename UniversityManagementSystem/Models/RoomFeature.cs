namespace UniversityManagementSystem.Models
{
    public class RoomFeature:BaseModel
    {
        public string RoomFeatureName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public List<RoomFeatureAllocation> RFA { get; set; }
    }
}
