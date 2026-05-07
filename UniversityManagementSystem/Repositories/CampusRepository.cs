using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class CampusRepository:BaseRepository<Campus>,ICampus
    {
        private readonly UniDbContext _uniDbContext;
        public CampusRepository(UniDbContext uniDbContext) : base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
