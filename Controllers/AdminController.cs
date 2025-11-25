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
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }


        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var users = await _userManager.Users
                .Include(u => u.Jobs)
                .Include(u => u.Applications)
                .ToListAsync();

            var userViewModels = users.Select(user => new AdminUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                IsVerified = user.IsVerified,
                Roles = _userManager.GetRolesAsync(user).Result.ToList(),
                UserType = user.Jobs.Any() ? "Employer" : "Job Seeker",
                CreatedDate = user.CreatedDate
            }).ToList();

            return View(userViewModels);
        }

        // GET: Admin/EditUser/{id}
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new AdminEditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                IsVerified = user.IsVerified,
                CurrentRoles = roles.ToList(),
                AllRoles = new List<string> { "Admin", "Employer", "JobSeeker" } 
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminEditUserViewModel model)
        {
            // Ensure AllRoles is populated when returning to view
            model.AllRoles = new List<string> { "Admin", "Employer", "JobSeeker" };

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update basic info
                user.Email = model.Email;
                user.UserName = model.Email;
                user.FullName = model.FullName;
                user.IsVerified = model.IsVerified;

                // Update roles
                var currentRoles = await _userManager.GetRolesAsync(user);

                // Only modify roles that changed
                var rolesToRemove = currentRoles.Except(model.SelectedRoles).ToList();
                var rolesToAdd = model.SelectedRoles.Except(currentRoles).ToList();

                if (rolesToRemove.Any())
                {
                    await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                }

                if (rolesToAdd.Any())
                {
                    await _userManager.AddToRolesAsync(user, rolesToAdd);
                }

                // Save changes
                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    AddIdentityErrors(result);
                    return View(model);
                }

                await transaction.CommitAsync();
                TempData["Success"] = "User updated successfully";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = $"Error updating user: {ex.Message}";
                return View(model);
            }

            return RedirectToAction(nameof(Dashboard));
        }

        private void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteUser(string id)
{
    var user = await _userManager.FindByIdAsync(id);
    if (user == null) return NotFound();

    // Prevent admin from deleting themselves
    if (user.Id == _userManager.GetUserId(User))
    {
        TempData["Error"] = "You cannot delete your own account";
        return RedirectToAction(nameof(Dashboard));
    }

    using var transaction = await _context.Database.BeginTransactionAsync();
    try
    {
        // Delete user's jobs and related applications
        var jobs = await _context.Jobs
            .Include(j => j.Applications)
            .Where(j => j.EmployerId == user.Id)
            .ToListAsync();

        // Delete job applications for these jobs
        foreach (var job in jobs)
        {
            _context.JobApplications.RemoveRange(job.Applications);
        }

        // Delete the jobs themselves
        _context.Jobs.RemoveRange(jobs);

        // Delete applications where user is the applicant
        var userApplications = await _context.JobApplications
            .Where(a => a.UserId == user.Id)
            .ToListAsync();
        _context.JobApplications.RemoveRange(userApplications);

        // Delete the user
        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Error deleting user";
            return RedirectToAction(nameof(Dashboard));
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] = "User and all related data deleted successfully";
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        TempData["Error"] = $"Error deleting user: {ex.Message}";
    }

    return RedirectToAction(nameof(Dashboard));
}
        // POST: Admin/ToggleVerification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVerification(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.IsVerified = !user.IsVerified;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = $"User verification {(user.IsVerified ? "approved" : "revoked")}";
            return RedirectToAction(nameof(Dashboard));
        }
    }
}