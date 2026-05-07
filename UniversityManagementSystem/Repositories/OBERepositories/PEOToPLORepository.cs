using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Repositories.OBERepositories
{
    public class PEOToPLORepository:BaseRepository<PEOToPLO>,IPEOToPLO
    {
        private readonly UniDbContext _uniDbContext;
        public PEOToPLORepository(UniDbContext uniDbContext) : base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
