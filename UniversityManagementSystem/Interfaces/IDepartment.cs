using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IDepartment:IBaseRepository<Department>
    {
        public void Save();
    }
}
