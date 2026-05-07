using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class DesignationRepository:BaseRepository<Designation>,IDesignation
    {
        private readonly UniDbContext _uniDbContext;
        public DesignationRepository(UniDbContext dbContext) : base(dbContext)
        {
            _uniDbContext = dbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
