using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Interfaces.IUser
{
    public interface IUserInfo:IBaseRepository<UserInfo>
    {
        public void Save();
    }
}
