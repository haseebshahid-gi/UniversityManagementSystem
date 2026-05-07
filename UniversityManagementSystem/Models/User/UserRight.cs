namespace UniversityManagementSystem.Models.UserType
{
    public class UserRight:BaseModel
    {
        public string RightCode { get; set; }
        public string UserRightName { get; set; }
        public string URL { get; set; }
        public string TabName { get; set; }
        public List<UserRightAloc> userRightAlocs { get; set; }
    }
}
