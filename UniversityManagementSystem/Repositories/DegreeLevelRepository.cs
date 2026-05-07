using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class DegreeLevelRepository:BaseRepository<DegreeLevel>,IDegreeLevel
    {
        private readonly UniDbContext _context;
        public DegreeLevelRepository(UniDbContext context) : base(context)
        {
            _context = context;
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
