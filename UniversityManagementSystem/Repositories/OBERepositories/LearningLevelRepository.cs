using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Repositories.OBERepositories
{
    public class LearningLevelRepository:BaseRepository<LearningLevel>,ILearningLevel
    {
        private readonly UniDbContext _uniDbContext;
        public LearningLevelRepository(UniDbContext uniDbContext):base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
