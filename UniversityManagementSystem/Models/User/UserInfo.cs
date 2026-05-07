namespace UniversityManagementSystem.Models.UserType
{
    public class UserInfo:BaseModel
    {
        public string UiUser { get; set; }
        public string UiPass { get; set; }
        public string UserName { get; set; }
        public List<UserTypeAloc> UserTypeAlocs { get; set; }
    }
}
