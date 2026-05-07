using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Repositories.OBERepositories
{
    public class LearningTypeRepository: BaseRepository<LearningType>, ILearningType
    {
        private readonly UniDbContext _uniDbContext;
        public LearningTypeRepository(UniDbContext uniDbContext) : base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
