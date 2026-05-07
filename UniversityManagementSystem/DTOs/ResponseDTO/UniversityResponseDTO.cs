namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class UniversityResponseDTO:BaseResponseDTO
    {
        public string UniversityName { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public DateTime EstablishedIn { get; set; }
    }
}
