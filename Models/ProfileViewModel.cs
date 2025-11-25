using System.Collections.Generic;

namespace findmejob.Models
{
    public class JobSeekerProfileViewModel
    {
        public ApplicationUser User { get; set; }
        public List<JobApplication> Applications { get; set; }
    }

    public class EmployerProfileViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Job> PostedJobs { get; set; }
        public Dictionary<int, List<JobApplication>> JobApplications { get; set; }
    }
}