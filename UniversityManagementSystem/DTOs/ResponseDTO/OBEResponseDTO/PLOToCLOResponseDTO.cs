using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO
{
    public class PLOToCLOResponseDTO:BaseResponseDTO
    {
        public int PLOId { get; set; }
        public PLO PLO { get; set; }
        public int CLOId { get; set; }
        public CLO CLO { get; set; }
        public string Weightage { get; set; }
    }
}
