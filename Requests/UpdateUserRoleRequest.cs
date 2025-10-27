namespace TestApi3K.Requests
{
    public class UpdateUserRoleRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string NewRole { get; set; } = "Student"; // "Admin" или "Student"
    }
}
