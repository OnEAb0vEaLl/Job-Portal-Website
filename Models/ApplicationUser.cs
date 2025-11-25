using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace findmejob.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string FullName { get; set; }
        public bool IsVerified { get; set; }

        public byte[]? ResumeFile { get; set; }
        public string? ResumeFileName { get; set; }
        public string? ResumeContentType { get; set; }

        public byte[]? ProfilePhotoFile { get; set; }
        public string? ProfilePhotoFileName { get; set; }
        public string? ProfilePhotoContentType { get; set; }

        [StringLength(1000)]
        public string? Qualifications { get; set; }

        [StringLength(1000)]
        public string? Experience { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CompanyLocation  { get; set; }
        public string? CompanyDescription { get; set; }
        public List<JobApplication> Applications { get; set; } = new List<JobApplication>();
        public List<Job> Jobs { get; set; } = new List<Job>();

    }
}