using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Interfaces.IOBE
{
    public interface ICLOToSubject:IBaseRepository<CLOToSubject>
    {
        public void Save();
    }
}
