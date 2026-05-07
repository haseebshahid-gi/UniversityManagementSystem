using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IRoomTypeAloc:IBaseRepository<RoomTypeAllocation>
    {
        public void Save();
    }
}
