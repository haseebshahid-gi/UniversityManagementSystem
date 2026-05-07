using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Interfaces.IOBE
{
    public interface ILearningLevel:IBaseRepository<LearningLevel>
    {
        public void Save();
    }
}
