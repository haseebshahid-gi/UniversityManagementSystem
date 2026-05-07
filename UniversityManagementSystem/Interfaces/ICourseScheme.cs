using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface ICourseScheme:IBaseRepository<CourseScheme>
    {
        public void Save();
    }
}
