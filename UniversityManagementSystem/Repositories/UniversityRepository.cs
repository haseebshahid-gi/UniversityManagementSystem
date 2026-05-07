using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class UniversityRepository:BaseRepository<University>, IUniversityRepository
    {
        private readonly UniDbContext _uniDbContext;
        public UniversityRepository(UniDbContext dbContext) : base(dbContext)
        {
            _uniDbContext=dbContext;
        }
        public void Save()
        {
            _uniDbContext.SaveChanges();
        }
    }
}
