using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface ISubjectType:IBaseRepository<SubjectType>
    {
        public void Save();
    }
}
