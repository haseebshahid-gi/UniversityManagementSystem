using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO
{
    public class CLOToSubjectResponseDTO:BaseResponseDTO
    {
        public int CLOId { get; set; }
        public CLO CLO { get; set; }
        public int CourseSchemeId { get; set; }
        public int ProgramSessionId { get; set; }
    }
}
