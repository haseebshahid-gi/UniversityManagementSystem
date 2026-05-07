using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Repositories.UserRepositories
{
    public class UserRightRepository:BaseRepository<UserRight>,IUserRight
    {
        private readonly UniDbContext _options;
        public UserRightRepository(UniDbContext options) : base(options)
        {
            _options= options;
        }
        public void Save()
        {
            _options.SaveChanges();
        }
    }
}
