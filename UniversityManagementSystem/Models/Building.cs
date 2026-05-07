namespace UniversityManagementSystem.Models
{
    public class Building:BaseModel
    {
        public string BuildingName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public DateTime EstablishedIn { get; set; }
        public string Address { get; set; }
        public int CampusId { get; set; }
        public Campus campus { get; set; }
        public List<Floor> Floors { get; set; }
    }
}
