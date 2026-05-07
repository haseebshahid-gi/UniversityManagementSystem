using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataBase;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Interfaces.IOBE;
using UniversityManagementSystem.Interfaces.IUser;
using UniversityManagementSystem.Interfaces.IUserType;
using UniversityManagementSystem.Repositories;
using UniversityManagementSystem.Repositories.OBERepositories;
using UniversityManagementSystem.Repositories.UserRepositories;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Services.OBEServices;
using UniversityManagementSystem.Services.UserServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<UniDbContext>(DbContextOptions => DbContextOptions.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped<IUniversityRepository, UniversityRepository>();
builder.Services.AddScoped<UniversityServices>();
builder.Services.AddScoped<ICampus, CampusRepository>();
builder.Services.AddScoped<CampusServices>();
builder.Services.AddScoped<IBuilding, BuildingRepository>();
builder.Services.AddScoped<BuildingServices>();
builder.Services.AddScoped<IDesignation, DesignationRepository>();
builder.Services.AddScoped<DesignationServices>();
builder.Services.AddScoped<IDegreeLevel, DegreeLevelRepository>();
builder.Services.AddScoped<DegreeLevelServices>();
builder.Services.AddScoped<IFaculty, FacultyRepository>();
builder.Services.AddScoped<FacultyServices>();
builder.Services.AddScoped<IFacultyCampus, FacultyCampusRepository>();
builder.Services.AddScoped<FacultyCampusServices>();
builder.Services.AddScoped<IFloor, FloorRepository>();
builder.Services.AddScoped<FloorServices>();
builder.Services.AddScoped<IProgramSession, ProgramSessionRepository>();
builder.Services.AddScoped<ProgramSessionServices>();
builder.Services.AddScoped<IRoom, RoomRepository>();
builder.Services.AddScoped<RoomServices>();
builder.Services.AddScoped<IRoomFeature, RoomFeatureRepository>();
builder.Services.AddScoped<RoomFeatureServices>();
builder.Services.AddScoped<IRoomFeatureAloc, RoomFeatureAlocRepository>();
builder.Services.AddScoped<RoomFeatureAlocServices>();
builder.Services.AddScoped<IRoomType, RoomTypeRepository>();
builder.Services.AddScoped<RoomTypeServices>();
builder.Services.AddScoped<IRoomTypeAloc, RoomTypeAlocRepository>();
builder.Services.AddScoped<RoomTypeAlocServices>();
builder.Services.AddScoped<ISemester, SemesterRepository>();
builder.Services.AddScoped<SemesterServices>();
builder.Services.AddScoped<IStructureType, StructureTypeRepository>();
builder.Services.AddScoped<StructureTypeServices>();
builder.Services.AddScoped<IStructureUnit, StructureUnitRepository>();
builder.Services.AddScoped<StructureUnitServices>();
builder.Services.AddScoped<IStructureDesignation, StructureDesignationRepository>();
builder.Services.AddScoped<StructureDesignationServices>();
builder.Services.AddScoped<ISubjectType, SubjectTypeRepository>();
builder.Services.AddScoped<SubjectTypeServices>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<SubjectServices>();
builder.Services.AddScoped<ICourseScheme, CourseSchemeRepository>();
builder.Services.AddScoped<CourseSchemeServices>();
builder.Services.AddScoped<IDegreeProgram, DegreeProgramRepository>();
builder.Services.AddScoped<DegreeProgramServices>();
builder.Services.AddScoped<IDepartment, DepartmentRepository>();
builder.Services.AddScoped<DepartmentServices>();
builder.Services.AddScoped<IInstitute, InstituteRepository>();
builder.Services.AddScoped<InstituteServices>();
//OBE
builder.Services.AddScoped<ICLO, CLORepository>();
builder.Services.AddScoped<CLOServices>();
builder.Services.AddScoped<IPLO, PLORepository>();
builder.Services.AddScoped<PLOServices>();
builder.Services.AddScoped<IPEO, PEORepository>();
builder.Services.AddScoped<PEOServices>();
builder.Services.AddScoped<ICLOToSubject, CLOToSubjectRepository>();
builder.Services.AddScoped<CLOToSubjectServices>();
builder.Services.AddScoped<IPEOToPLO,PEOToPLORepository>();
builder.Services.AddScoped<PEOToPLOServices>();
builder.Services.AddScoped<IPLOToCLO, PLOToCLORepository>();
builder.Services.AddScoped<PLOToCLOServices>();
builder.Services.AddScoped<ILearningLevel, LearningLevelRepository>();
builder.Services.AddScoped<LearningLevelServices>();
builder.Services.AddScoped<ILearningType, LearningTypeRepository>();
builder.Services.AddScoped<LearningLevelServices>();
//UserType
builder.Services.AddScoped<IUserInfo, UserInfoRepository>();
builder.Services.AddScoped<UserInfoServices>();
builder.Services.AddScoped<IUserType, UserTypeRepository>();
builder.Services.AddScoped<UserTypeServices>();
builder.Services.AddScoped<IUserRight, UserRightRepository>();
builder.Services.AddScoped<UserRightServices>();
builder.Services.AddScoped<IUserTypeAloc, UserTypeAlocRepository>();
builder.Services.AddScoped<UserTypeAlocServices>();
builder.Services.AddScoped<IUserRightAloc,UserRightAlocRepository>();
builder.Services.AddScoped<UserRightAlocServices>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost3000", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors("AllowLocalhost3000");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
