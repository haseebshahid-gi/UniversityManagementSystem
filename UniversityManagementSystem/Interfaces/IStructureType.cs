using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IStructureType:IBaseRepository<StructureType>
    {
        public void Save();
    }
}
