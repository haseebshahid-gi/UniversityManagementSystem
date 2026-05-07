using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class RoomTypeAlocRepository : BaseRepository<RoomTypeAllocation>, IRoomTypeAloc
    {

        private readonly UniDbContext _uniDbContext;
        public RoomTypeAlocRepository(UniDbContext uniDbContext) : base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }

    }
}
