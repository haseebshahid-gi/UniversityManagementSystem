using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class StructureDesignationRepository:BaseRepository<StructureDesignation>,IStructureDesignation
    {
        private readonly UniDbContext _uni;
        public StructureDesignationRepository(UniDbContext uni) : base(uni)
        {
            _uni = uni;
        }
        public void Save()
        {
            _uni.SaveChanges();
        }
    }
}
