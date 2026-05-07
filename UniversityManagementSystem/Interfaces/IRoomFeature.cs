using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IRoomFeature:IBaseRepository<RoomFeature>
    {
        public void Save();
    }
}
