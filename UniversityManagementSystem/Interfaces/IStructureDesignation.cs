using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IStructureDesignation:IBaseRepository<StructureDesignation>
    {
        public void Save();
    }
}
