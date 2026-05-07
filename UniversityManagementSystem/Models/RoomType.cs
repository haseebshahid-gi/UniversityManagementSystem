namespace UniversityManagementSystem.Models
{
    public class RoomType:BaseModel
    {
        public string RoomTypeName { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public List<RoomTypeAllocation> Allocation { get; set; }
    }
}
