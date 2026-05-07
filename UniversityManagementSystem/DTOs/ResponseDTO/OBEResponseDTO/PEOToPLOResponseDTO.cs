using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOs.ResponseDTO.OBEResponseDTO
{
    public class PEOToPLOResponseDTO:BaseResponseDTO
    {
        public int PEOId { get; set; }
        public PEO PEO { get; set; }
        public int PLOId { get; set; }
        public PLO PLO { get; set; }
        public string Weightage { get; set; }
    }
}
