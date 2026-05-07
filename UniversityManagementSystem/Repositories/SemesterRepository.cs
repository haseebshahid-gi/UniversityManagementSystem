using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class SemesterRepository:BaseRepository<Semester>,ISemester
    {
        private readonly UniDbContext _uniDbContext;
        public SemesterRepository(UniDbContext dbContext) : base(dbContext)
        {
            _uniDbContext = dbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
