using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IFloor:IBaseRepository<Floor>
    {
        public void Save();
    }
}
