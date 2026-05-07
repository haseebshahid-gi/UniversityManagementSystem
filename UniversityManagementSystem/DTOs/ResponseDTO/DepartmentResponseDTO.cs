namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class DepartmentResponseDTO:BaseResponseDTO
    {
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public DateTime EstablishedIn { get; set; }
        public int Code { get; set; }
        public int InstituteID { get; set; }
    }
}
