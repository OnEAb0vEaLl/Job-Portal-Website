using System.ComponentModel.DataAnnotations;

namespace findmejob.Models
{
    public class EditEmployerProfileViewModel
    {
        
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? CompanyLocation { get; set; }
        public string? CompanyDescription { get; set; }

        // Profile photo properties
        public IFormFile? ProfilePhotoUpload { get; set; }
        public bool HasProfilePhoto { get; set; }

        // Add verification status
        public bool IsVerified { get; set; }  // <-- This replaces Model.User.IsVerified
    }
}