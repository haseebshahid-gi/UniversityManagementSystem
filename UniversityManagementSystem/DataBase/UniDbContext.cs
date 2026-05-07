using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Models.OBE;
using UniversityManagementSystem.Models.UserType;

namespace UniversityManagementSystem.DataBase
{
    public class UniDbContext:DbContext
    {
        public UniDbContext(DbContextOptions<UniDbContext> options) : base(options) { }
        public DbSet<University> UniversityInfo {  get; set; }
        public DbSet<Campus> Campus { get; set; }
       public DbSet<Building> Buildings { get; set; }
        public DbSet<Floor> Floor { get; set; }
        public DbSet<Room> Room { get; set; }
        public DbSet<RoomType> RoomType { get; set; }
        public DbSet<RoomFeature> RoomFeatures { get; set; }
        public DbSet<RoomTypeAllocation> RoomTypeAllocation { get; set; }
        public DbSet<RoomFeatureAllocation> RoomFeatureAllocations { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<FacultyCampus> FacultyCampuses { get; set; }
        public DbSet<Institute> Institutes { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<DegreeLevel> DegreeLevels { get; set; }
        public DbSet<DegreeProgram> DegreeProgram { get; set; }
        public DbSet<ProgramSession> ProgramSessions { get; set; }
        public DbSet<CourseScheme> CourseSchemes { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<StructureDesignation> StructureDesignations { get; set; }
        public DbSet<StructureType> StructureTypes { get; set; }
        public DbSet<StructureUnit> StructureUnits { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<SubjectType> SubjectTypes { get; set; }
        //UserRight
        public DbSet<UserInfo> UserInfos {get; set; }
        public DbSet<UserRight> UserRights { get; set; }
        public DbSet<UserRightAloc> UserRightAlocs { get; set; }
        public DbSet<UserType> UserTypes { get; set; }
        public DbSet<UserTypeAloc> UserTypesAloc { get; set; }
        //OBE
        public DbSet<PEO> PEOs { get; set; }
        public DbSet<PLO> PLOs { get; set; }
        public DbSet<CLO> CLOs { get; set; }
        public DbSet<PEOToPLO> PEOsToPLOs { get; set; }
        public DbSet<PLOToCLO> PLOsToCLOs { get; set; }
        public DbSet<CLOToSubject> CLOToSubjects { get; set; }
        public DbSet<LearningLevel> LearningLevels { get; set; }
        public DbSet<LearningType> LearningTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
