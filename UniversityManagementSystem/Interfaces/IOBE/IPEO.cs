using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Interfaces.IOBE
{
    public interface IPEO:IBaseRepository<PEO>
    {
        public void Save();
    }
}
