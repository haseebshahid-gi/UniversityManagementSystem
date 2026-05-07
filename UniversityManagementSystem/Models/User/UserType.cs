namespace UniversityManagementSystem.Models.UserType
{
    public class UserType:BaseModel
    {
        public string UserTypeCode { get; set; }
        public string UserTypeName { get; set; }
        public List<UserRightAloc> UserRightAlocs { get; set; }
        public List<UserTypeAloc> UserTypeAlocs { get; set; }
    }
}
