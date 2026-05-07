using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Interfaces.IUserType
{
    public interface IUserTypeAloc:IBaseRepository<UserTypeAloc>
    {
        public void Save();
    }
}
