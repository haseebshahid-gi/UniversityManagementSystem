using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Interfaces.IUser
{
    public interface IUserType:IBaseRepository<UserType>
    {
        public void Save();
    }
}
