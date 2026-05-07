using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Repositories
{
    public class StructureUnitRepository:BaseRepository<StructureUnit>,IStructureUnit
    {
        private readonly UniDbContext _uni;
        public StructureUnitRepository(UniDbContext uni) : base(uni)
        {
            _uni = uni;
        }
        public void Save()
        {
            _uni.SaveChanges();
        }
    }
}
