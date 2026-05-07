using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IFaculty:IBaseRepository<Faculty>
    {
        public void Save();
    }
}
