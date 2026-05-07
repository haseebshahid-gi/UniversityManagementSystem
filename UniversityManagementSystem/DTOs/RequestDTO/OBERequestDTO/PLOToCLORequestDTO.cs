using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.DTOs.RequestDTO.OBERequestDTO
{
    public class PLOToCLORequestDTO
    {
        public int Id { get; set; }
        public int PLOId { get; set; }
        public PLO PLO { get; set; }
        public int CLOId { get; set; }
        public CLO CLO { get; set; }
        public string Weightage { get; set; }
    }
}
