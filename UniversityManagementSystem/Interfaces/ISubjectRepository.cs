using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface ISubjectRepository:IBaseRepository<Subject>
    {
        public void Save();
    }
}
