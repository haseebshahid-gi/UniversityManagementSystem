using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.DTOs.ResponseDTO
{
    public class SubjectTypeResponseDTO:BaseModel
    {
        public string SubjectTypeName { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
    }
}
