using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IDegreeProgram:IBaseRepository<DegreeProgram>
    {
        public void Save();
    }
}
