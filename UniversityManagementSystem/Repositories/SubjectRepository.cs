using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class SubjectRepository:BaseRepository<Subject>,ISubjectRepository
    {
        private readonly UniDbContext _uniDbContext;
        public SubjectRepository(UniDbContext uniDbContext) : base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
