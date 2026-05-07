namespace UniversityManagementSystem.Models
{
    public class RoomTypeAllocation: BaseModel
    {
        public int RoomId { get; set; }
        public int RoomTypeId { get; set; }
        public Room Room { get; set; }
        public RoomType RoomType { get; set; }
        
    }
}
