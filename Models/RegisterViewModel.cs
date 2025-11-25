namespace findmejob.Models
{
    public class RegisterViewModel
    {
        public string FullName { get; set; } // Used for both user full name & employer company name
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "JobSeeker" or "Employer"
    }
}
