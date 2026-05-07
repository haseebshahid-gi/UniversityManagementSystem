using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class FacultyRepository: BaseRepository<Faculty>,IFaculty
    {
        private readonly UniDbContext _uniDbContext;
        public FacultyRepository(UniDbContext uniDbContext):base(uniDbContext) 
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
