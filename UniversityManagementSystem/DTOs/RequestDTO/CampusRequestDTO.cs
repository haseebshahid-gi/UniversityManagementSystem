namespace UniversityManagementSystem.DTOs.RequestDTO
{
    public class CampusRequestDTO
    {
        public int Id { get; set; }
        public string CampusName { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime EstablishedIn { get; set; }
        public string Address { get; set; }
        public int UniversityID { get; set; }
    }
}
