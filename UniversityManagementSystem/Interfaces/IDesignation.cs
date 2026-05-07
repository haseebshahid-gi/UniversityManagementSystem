using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IDesignation:IBaseRepository<Designation>
    {
        public void Save();
    }
}
