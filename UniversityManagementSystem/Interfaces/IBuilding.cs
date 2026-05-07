using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IBuilding:IBaseRepository<Building>
    {
        public void Save();
    }
}
