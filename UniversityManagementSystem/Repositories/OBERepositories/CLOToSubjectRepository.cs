using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Repositories.OBERepositories
{
    public class CLOToSubjectRepository:BaseRepository<CLOToSubject>,ICLOToSubject
    {
        private readonly UniDbContext _context;
        public CLOToSubjectRepository(UniDbContext context) : base(context)
        {
            _context = context;
        }
        public void Save()
        {

        }
    }
}
