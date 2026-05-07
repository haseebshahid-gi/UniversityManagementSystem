namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class BuildingResponseDTO:BaseResponseDTO
    {
        public string BuildingName { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public DateTime EstablishedIn { get; set; }
        public string Address { get; set; }
        public int CampusId { get; set; }
    }
}
