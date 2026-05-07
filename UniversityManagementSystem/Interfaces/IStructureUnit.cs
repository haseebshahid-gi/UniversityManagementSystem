using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IStructureUnit:IBaseRepository<StructureUnit>
    {
        public void Save();
    }
}
