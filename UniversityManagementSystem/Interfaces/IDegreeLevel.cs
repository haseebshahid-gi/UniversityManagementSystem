using UniversityManagementSystem.Models;
using UniversityManagementSystem.Repositories;

namespace UniversityManagementSystem.Interfaces
{
    public interface IDegreeLevel:IBaseRepository<DegreeLevel>
    {
        public void Save();
    }
}
