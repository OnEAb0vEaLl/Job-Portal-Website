namespace findmejob.Models
{
    public class RoleViewModel
    {
        public IList<string> UserRoles { get; set; } = new List<string>();
        public string UserId { get; set; }
        public string Email { get; set; }
        public bool IsVerified { get; set; }
        public string CurrentRole => UserRoles?.FirstOrDefault() ?? "No Role";
    }
}