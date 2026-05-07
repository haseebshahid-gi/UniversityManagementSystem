using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IInstitute:IBaseRepository<Institute>
    {
        public void Save();
    }
}
