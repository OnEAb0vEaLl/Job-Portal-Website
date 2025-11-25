using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace findmejob.Models
{
    public class EditJobSeekerProfileViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        // Make file inputs completely optional
        [DataType(DataType.Upload)]
        [Display(Name = "Resume")]
        [FileExtensions("pdf,doc,docx", ErrorMessage = "Only PDF/DOC/DOCX files allowed")]
        [MaxFileSize(5 * 1024 * 1024)]
        public IFormFile? ResumeUpload { get; set; }

        [DataType(DataType.Upload)]
        [Display(Name = "Profile Photo")]
        [FileExtensions("png,jpg,jpeg", ErrorMessage = "Only PNG/JPG/JPEG images allowed")]
        [MaxFileSize(2 * 1024 * 1024)]
        public IFormFile? ProfilePhotoUpload { get; set; }

        public string? Qualifications { get; set; }
        public string? Experience { get; set; }
        public bool HasResume { get; set; }
        public bool HasProfilePhoto { get; set; }
    }
}

  

    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;

        public MaxFileSizeAttribute(int maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult IsValid(
            object value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                if (file.Length > _maxFileSize)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            return ValidationResult.Success;
        }
    }

    public class FileExtensionsAttribute : ValidationAttribute
    {
        private readonly HashSet<string> _extensions;

        public FileExtensionsAttribute(string extensions)
        {
            _extensions = new HashSet<string>(
                extensions.Split(',').Select(e => e.TrimStart('.').ToLowerInvariant())
            );
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                var extension = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
                if (!_extensions.Contains(extension))
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            return ValidationResult.Success;
        }
    }

