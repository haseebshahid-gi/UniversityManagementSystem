using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Interfaces.IOBE
{
    public interface ILearningType:IBaseRepository<LearningType>
    {
        public void Save();
    }
}
