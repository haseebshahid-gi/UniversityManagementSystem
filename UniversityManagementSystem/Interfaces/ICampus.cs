using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface ICampus:IBaseRepository<Campus>
    {
        public void Save();
    }
}
