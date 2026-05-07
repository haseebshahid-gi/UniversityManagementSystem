using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Interfaces.IOBE
{
    public interface IPEOToPLO:IBaseRepository<PEOToPLO>
    {
        public void Save();
    }
}
