using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Interfaces.IOBE
{
    public interface IPLO:IBaseRepository<PLO>
    {
        public void Save();
    }
}
