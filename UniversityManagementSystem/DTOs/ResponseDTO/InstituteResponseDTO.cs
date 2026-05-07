namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class InstituteResponseDTO:BaseResponseDTO
    {
        public string InstituteName { get; set; }
        public string Description { get; set; }
        public DateTime EstablishedIn { get; set; }
        public int Code { get; set; }
        public int FacultyCampusID { get; set; }
    }
}
