using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Repositories.UserRepositories
{
    public class UserTypeRepository:BaseRepository<UserType>,IUserType
    {
        private readonly UniDbContext uni;
        public UserTypeRepository(UniDbContext uniDb) : base(uniDb)
        {
            uni=uniDb;
        }
        public void Save()
        {
            uni.SaveChanges();
        }
    }
}
