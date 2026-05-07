using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Repositories.UserRepositories
{
    public class UserTypeAlocRepository:BaseRepository<UserTypeAloc>,IUserTypeAloc
    {
        private readonly UniDbContext _context;
        public UserTypeAlocRepository(UniDbContext context):base(context) 
        {
            _context = context;
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
