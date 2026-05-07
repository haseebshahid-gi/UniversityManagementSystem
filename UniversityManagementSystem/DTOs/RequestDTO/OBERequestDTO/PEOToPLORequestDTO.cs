using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO
{
    public class PEOToPLORequestDTO
    {
        public int Id { get; set; }
        public int PEOId { get; set; }
        public PEO PEO { get; set; }
        public int PLOId { get; set; }
        public PLO PLO { get; set; }
        public string Weightage { get; set; }
    }
}
