namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class FacultyResponseDTO:BaseResponseDTO
    {
        public string FacutyName {  get; set; }
        public string Description { get; set; }
        public DateTime EstablishedIn { get; set; }
        public int Code { get; set; }
        
    }
}
