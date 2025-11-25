namespace findmejob.Models
{
    public class AdminUserViewModel
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public bool IsVerified { get; set; }
        public List<string> Roles { get; set; }
        public string UserType { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
