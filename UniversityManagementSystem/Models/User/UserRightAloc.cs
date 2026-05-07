namespace UniversityManagementSystem.Models.UserType
{
    public class UserRightAloc:BaseModel
    {
        public int UserRightID { get; set; }
        public UserRight UserRight { get; set; }
        public int UserTypeId { get; set; }
        public UserType UserType { get; set; }

    }
}
