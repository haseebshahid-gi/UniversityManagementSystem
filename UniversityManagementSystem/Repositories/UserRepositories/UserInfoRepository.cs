using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Repositories.UserRepositories
{
    public class UserInfoRepository : BaseRepository<UserInfo>, IUserInfo
    {
        private readonly UniDbContext _uniDbContext;
        public UserInfoRepository(UniDbContext uniDbContext):base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
    
}
