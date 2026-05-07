using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IProgramSession:IBaseRepository<ProgramSession>
    {
        public void Save();
    }
}
