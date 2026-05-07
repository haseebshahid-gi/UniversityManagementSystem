using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IUniversityRepository:IBaseRepository<University>
    {
        public void Save();
    }
}
