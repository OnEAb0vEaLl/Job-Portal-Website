using Microsoft.AspNetCore.Identity;

namespace findmejob.Models
{
    public class User : IdentityUser
    {
        // Add navigation property for JobApplications
        public ICollection<JobApplication> Applications { get; set; }
        public ICollection<Job> Jobs { get; set; }

      

    }
}