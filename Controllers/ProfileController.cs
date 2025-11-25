using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using findmejob.Models;
using System.Linq;
using System.Threading.Tasks;
using findmejob.Data;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace findmejob.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ProfileController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IWebHostEnvironment hostingEnvironment)
        {
            _userManager = userManager;
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (await _userManager.IsInRoleAsync(user, "JobSeeker"))
            {
                return RedirectToAction("JobSeeker");
            }

            if (await _userManager.IsInRoleAsync(user, "Employer"))
            {
                return RedirectToAction("Employer");
            }

            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> JobSeeker()
        {
            var user = await _userManager.GetUserAsync(User);

            var applications = await _context.JobApplications
                .Include(ja => ja.Job)
                    .ThenInclude(j => j.Employer)
                .Where(ja => ja.UserId == user.Id)
                .ToListAsync();

            var model = new JobSeekerProfileViewModel
            {
                User = user,
                Applications = applications
            };

            return View(model);
        }

        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Employer()
        {
            var user = await _userManager.GetUserAsync(User);

            var postedJobs = await _context.Jobs
                .Include(j => j.Applications)
                    .ThenInclude(a => a.User)
                .Where(j => j.EmployerId == user.Id)
                .ToListAsync();

            var model = new EmployerProfileViewModel
            {
                User = user,
                PostedJobs = postedJobs,
                JobApplications = postedJobs.ToDictionary(
                    j => j.Id,
                    j => j.Applications.ToList())
            };

            return View(model);
        }
        [HttpGet]
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> EditJobSeeker()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(new EditJobSeekerProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Qualifications = user.Qualifications,
                Experience = user.Experience,
                // Pass existing file status to view
                HasResume = user.ResumeFile?.Length > 0,
                HasProfilePhoto = user.ProfilePhotoFile?.Length > 0
            });
        }

        [HttpPost]
        [Authorize(Roles = "JobSeeker")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJobSeeker(EditJobSeekerProfileViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            // Always repopulate file status from the current user
            model.HasResume = currentUser?.ResumeFile?.Length > 0;
            model.HasProfilePhoto = currentUser?.ProfilePhotoFile?.Length > 0;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            try
            {
                // Handle resume upload (optional)
                if (model.ResumeUpload is { Length: > 0 })
                {
                    if (!ValidateFileType(model.ResumeUpload, new[] { ".pdf", ".doc", ".docx" }))
                    {
                        ModelState.AddModelError("ResumeUpload", "Only PDF/DOC/DOCX files allowed");
                        return View(model);
                    }
                    using var resumeStream = new MemoryStream();
                    await model.ResumeUpload.CopyToAsync(resumeStream);
                    user.ResumeFile = resumeStream.ToArray();
                    user.ResumeFileName = model.ResumeUpload.FileName;
                    user.ResumeContentType = model.ResumeUpload.ContentType;
                }
                // No else clause - if no new resume is uploaded, the existing resume remains unchanged

                // Handle profile photo upload (optional)
                if (model.ProfilePhotoUpload is { Length: > 0 })
                {
                    if (!ValidateFileType(model.ProfilePhotoUpload, new[] { ".png", ".jpg", ".jpeg" }))
                    {
                        ModelState.AddModelError("ProfilePhotoUpload", "Only PNG/JPG/JPEG images allowed");
                        return View(model);
                    }
                    using var photoStream = new MemoryStream();
                    await model.ProfilePhotoUpload.CopyToAsync(photoStream);
                    user.ProfilePhotoFile = photoStream.ToArray();
                    user.ProfilePhotoFileName = model.ProfilePhotoUpload.FileName;
                    user.ProfilePhotoContentType = model.ProfilePhotoUpload.ContentType;
                }
                // No else clause - if no new photo is uploaded, the existing photo remains unchanged

                // Update other fields
                user.FullName = model.FullName;
                user.Email = model.Email;
                user.UserName = model.Email; // Ensure username matches email
                user.Qualifications = model.Qualifications;
                user.Experience = model.Experience;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", $"{error.Code}: {error.Description}");
                    }
                    return View(model);
                }

                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("JobSeeker");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error saving changes: {ex.Message}");
                return View(model);
            }
        }


        [HttpGet]
        public async Task<IActionResult> DownloadResume()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.ResumeFile == null) return NotFound();

            return File(user.ResumeFile, user.ResumeContentType, user.ResumeFileName);
        }

        [HttpGet]
        public async Task<IActionResult> ProfilePhoto()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.ProfilePhotoFile == null) return NotFound();

            return File(user.ProfilePhotoFile, user.ProfilePhotoContentType);
        }

        private bool ValidateFileType(IFormFile file, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        [HttpGet]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> EditEmployer()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            return View(new EditEmployerProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                CompanyLocation = user.CompanyLocation,
                CompanyDescription = user.CompanyDescription,
                IsVerified = user.IsVerified,  // <-- Populate verification status
                HasProfilePhoto = user.ProfilePhotoFile?.Length > 0
            });
        }

        [HttpPost]
        [Authorize(Roles = "Employer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployer(EditEmployerProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate HasProfilePhoto
                var currentUser = await _userManager.GetUserAsync(User);
                model.HasProfilePhoto = currentUser?.ProfilePhotoFile?.Length > 0;
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Handle profile photo upload
            if (model.ProfilePhotoUpload is { Length: > 0 })
            {
                if (!ValidateFileType(model.ProfilePhotoUpload, new[] { ".png", ".jpg", ".jpeg" }))
                {
                    ModelState.AddModelError("ProfilePhotoUpload", "Only PNG/JPG/JPEG allowed");
                    return View(model);
                }

                using var stream = new MemoryStream();
                await model.ProfilePhotoUpload.CopyToAsync(stream);
                user.ProfilePhotoFile = stream.ToArray();
                user.ProfilePhotoFileName = model.ProfilePhotoUpload.FileName;
                user.ProfilePhotoContentType = model.ProfilePhotoUpload.ContentType;
            }

            // Update other fields (existing code)
            user.FullName = model.FullName;
            user.Email = model.Email;
            user.CompanyLocation = model.CompanyLocation;
            user.CompanyDescription = model.CompanyDescription;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Employer");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }
        // Add to ProfileController.cs
        [AllowAnonymous]
        public async Task<IActionResult> ViewApplicant(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            return View(new ViewApplicantViewModel
            {
                User = user,
                Applications = await _context.JobApplications
                    .Include(a => a.Job)
                    .Where(a => a.UserId == userId)
                    .ToListAsync()
            });
        }
    }
}
