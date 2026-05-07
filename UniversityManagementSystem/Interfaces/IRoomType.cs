using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IRoomType:IBaseRepository<RoomType>
    {
        public void Save();
    }
}
