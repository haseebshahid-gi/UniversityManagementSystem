using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Models.OBE;

namespace UniversityManagementSystem.Repositories.OBERepositories
{
    public class PLOToCLORepository:BaseRepository<PLOToCLO>,IPLOToCLO
    {
        private readonly UniDbContext _uni;
        public PLOToCLORepository(UniDbContext uni):base(uni)
        {
            _uni = uni;
        }
        public void Save()
        {
            _uni.SaveChanges();
        }
    }
}
