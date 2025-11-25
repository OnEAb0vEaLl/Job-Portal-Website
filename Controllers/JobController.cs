using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using findmejob.Models;
using findmejob.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims; // Added for getting User ID

namespace findmejob.Controllers
{
    public class JobController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var jobs = _context.Jobs
                      .Include(j => j.Employer) 
                      .ToList();

           
            return View(jobs);
        }
        public async Task<IActionResult> GetAll()
        {
            var jobs = await _context.Jobs
                        .Include(j => j.Employer)
                        .Select(j => new
                        {
                            j.Id,
                            j.Title,
                            j.Category,
                            j.Location,
                            j.Salary,
                            j.ExperienceRequired,
                            j.Description,
                            EmployerUserName = j.Employer.UserName // Assuming you want the employer's UserName
                        })
                        .ToListAsync();

            return Json(jobs); 
        }



        [Authorize(Roles = "Employer,Admin")]
        // GET: Job/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Job/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Category,Location,Salary,ExperienceRequired,Description,EmployerId")] Job job)
        {
            if (ModelState.IsValid)
            {
                // If the EmployerId is not passed in the form, get it from the logged-in user
                if (string.IsNullOrEmpty(job.EmployerId))
                {
                    job.EmployerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                }

                _context.Add(job);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));  // Redirect to Job list (or other appropriate view)
            }

            return View(job);  // Return view with validation errors if not valid
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(m => m.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }


        [Authorize(Roles = "Employer,Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            // Only allow the Employer who created the job OR an Admin
            if (!isAdmin && job.EmployerId != userId)
            {
                return Forbid();
            }

            return View(job);
        }



        // POST: Job/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Category,Location,Salary,ExperienceRequired,Description")] Job job)
        {
            if (id != job.Id)
            {
                return NotFound();
            }

            // Ensure EmployerId is set from the logged-in user
            job.EmployerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ModelState.Remove("EmployerId"); // This line removes any existing model state errors for EmployerId

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(job);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true, message = "Job updated successfully!" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Jobs.Any(e => e.Id == job.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = "There were validation errors.", errors = errors });
            }

            return Json(new { success = false, message = "There was an error updating the job. Please try again." });
        }


        [Authorize(Roles = "Employer,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            // Only allow the Employer who created the job OR an Admin
            if (!isAdmin && job.EmployerId != userId)
            {
                return Forbid();
            }

            return View(job);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employer,Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            // Only allow the Employer who created the job OR an Admin
            if (!isAdmin && job.EmployerId != userId)
            {
                return Forbid();
            }

            // Remove related applications first
            _context.JobApplications.RemoveRange(job.Applications);
            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Job deleted successfully";
            return RedirectToAction("Index");
        }


        // Modify both Apply methods to use 'id' instead of 'jobId'
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> Apply(int id) // Changed from jobId
        {
            var job = await _context.Jobs
                .Include(j => j.Employer) // Ensure employer is loaded
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var hasApplied = await _context.JobApplications
                .AnyAsync(ja => ja.JobId == id && ja.UserId == userId);

            ViewBag.HasApplied = hasApplied;
            return View(job);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JobSeeker")]
        [ActionName("Apply")]
        public async Task<IActionResult> ApplyPost(int id) // Changed from jobId
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            if (await _context.JobApplications
                .AnyAsync(ja => ja.JobId == id && ja.UserId == userId))
            {
                TempData["Warning"] = "You've already applied to this position";
                return RedirectToAction("Details", new { id });
            }

            var application = new JobApplication
            {
                JobId = id,
                UserId = userId,
                AppliedDate = DateTime.Now,
                Status = "Pending"
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Application submitted successfully!";
            return RedirectToAction("index", new { id });
        }
    }
}
