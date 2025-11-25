// Controllers/ApplicationController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using findmejob.Models;
using System.Linq;
using System.Threading.Tasks;
using findmejob.Data;

namespace findmejob.Controllers
{
    [Authorize]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Job Seeker View: List all applications with status
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var applications = await _context.JobApplications
                .Include(a => a.Job)
                    .ThenInclude(j => j.Employer)
                .Where(a => a.UserId == user.Id)
                .ToListAsync();

            return View(applications);
        }

        // Employer View: List applications for their jobs
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> EmployerApplications()
        {
            var employer = await _userManager.GetUserAsync(User);

            var jobsWithApplications = await _context.Jobs
                .Include(j => j.Applications)
                    .ThenInclude(a => a.User)
                .Where(j => j.EmployerId == employer.Id)
                .ToListAsync();

            return View(jobsWithApplications);
        }

        // Update Application Status
        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> UpdateStatus(int applicationId, string newStatus)
        {
            var application = await _context.JobApplications
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application != null)
            {
                application.Status = newStatus;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Status updated successfully!";
            }

            return RedirectToAction("EmployerApplications");
        }
    }
}