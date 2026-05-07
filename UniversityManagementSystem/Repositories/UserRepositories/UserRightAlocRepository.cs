using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Repositories.UserRepositories
{
    public class UserRightAlocRepository:BaseRepository<UserRightAloc>,IUserRightAloc
    {
        private readonly UniDbContext _uniDbContext;
        public UserRightAlocRepository(UniDbContext uniDbContext):base(uniDbContext)
        {
            _uniDbContext = uniDbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
