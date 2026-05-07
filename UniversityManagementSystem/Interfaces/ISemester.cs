using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface ISemester:IBaseRepository<Semester>
    {
        public void Save();
    }
}
