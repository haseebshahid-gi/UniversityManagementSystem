using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO
{
    public class CLOToSubjectRequestDTO
    {
        public int Id { get; set; }
        public int CLOId { get; set; }
        public CLO CLO { get; set; }
        public int CourseSchemeId { get; set; }
        public int ProgramSessionId { get; set; }
    }
}
