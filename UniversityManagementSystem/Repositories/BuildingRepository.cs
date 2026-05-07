using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class BuildingRepository:BaseRepository<Building>,IBuilding
    {
        private readonly UniDbContext _uniDbContext;
        public BuildingRepository(UniDbContext uniDbContext):base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
