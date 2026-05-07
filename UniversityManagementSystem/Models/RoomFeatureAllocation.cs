namespace UniversityManagementSystem.Models
{
    public class RoomFeatureAllocation:BaseModel
    {
        public int RoomId { get; set; }
        public int RoomFeatureId { get; set; }
        public Room Room { get; set; }
        public RoomFeature RoomFeature { get; set; }
        public int Quantity { get; set; }
    }
}
