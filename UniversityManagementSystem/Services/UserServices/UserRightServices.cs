using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.DTOMappers.UserDTOMappers;
using UniversityManagementSystem.DTOMappers.UserTypeDTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO.UserRequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO.UserResponse;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.Services.UserServices
{
    public class UserRightServices
    {
        private readonly IUserRight _right;
        public UserRightServices(IUserRight right)
        {
            _right = right;
        }

        public UserRight AddUserRight(UserRightRequestDTO request)
        {
            UserRight rights = UserRightDTOMappers.UserRightDTOToEntityMapper(request);
            rights.CreatedAt = DateTime.Now;
            _right.Add(rights);
            _right.Save();
            return rights;
        }
        public List<UserRightResponseDTO> GetAll()
        {
            List<UserRight> learnings = _right.GetAll().ToList();
            return UserRightDTOMappers.EntitiesToUseRightDTOs(learnings);
        }
        public bool RemoveUserRight(int? id)
        {
            UserRight levels = _right.Get(ans => ans.Id == id);
            _right.Remove(levels);
            _right.Save();
            return true;
        }
    }
}
