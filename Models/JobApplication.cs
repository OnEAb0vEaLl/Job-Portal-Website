// Models/JobApplication.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace findmejob.Models
{
    public class JobApplication
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int JobId { get; set; }
        public Job Job { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]  // Reference ApplicationUser
        public ApplicationUser User { get; set; } // Changed from "User" to "ApplicationUser"

        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime AppliedDate { get; set; }


    }
}