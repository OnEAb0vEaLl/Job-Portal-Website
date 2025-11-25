using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace findmejob.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public decimal Salary { get; set; }

        [Required]
        public int ExperienceRequired { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string EmployerId { get; set; }

        [ValidateNever] // Prevent validation on Employer navigation property
        [ForeignKey("EmployerId")]
        public ApplicationUser Employer { get; set; }

        // List of job applications
        public List<JobApplication> Applications { get; set; } = new List<JobApplication>();

        // This is a new property to get the Employer's username (nullable)
        public string? EmployerUserName => Employer?.UserName; // Nullable string to handle null values
    }
}
