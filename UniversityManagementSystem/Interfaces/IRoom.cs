using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IRoom:IBaseRepository<Room>
    {
        public void Save();
    }
}
