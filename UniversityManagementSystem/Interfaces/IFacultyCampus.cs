using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Interfaces
{
    public interface IFacultyCampus:IBaseRepository<FacultyCampus>
    {
        public void Save();
    }
}
