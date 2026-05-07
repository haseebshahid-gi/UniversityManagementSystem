using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Interfaces.IUserType
{
    public interface IUserRightAloc:IBaseRepository<UserRightAloc>
    {
        public void Save();
    }
}
