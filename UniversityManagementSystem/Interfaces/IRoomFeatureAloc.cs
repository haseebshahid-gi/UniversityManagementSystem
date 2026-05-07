using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IRoomFeatureAloc:IBaseRepository<RoomFeatureAllocation>
    {
        public void Save();
    }
}
