using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using findmejob.Models;

namespace findmejob.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser> // Replace 'User' with 'ApplicationUser'
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Define DbSet properties for the models
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Calls Identity configuration

            // JobApplication -> Job (One-to-Many)
            modelBuilder.Entity<JobApplication>()
                .HasOne(j => j.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(j => j.JobId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading delete when Job is deleted

            // JobApplication -> User (One-to-Many)
            modelBuilder.Entity<JobApplication>()
                .HasOne(j => j.User)
                .WithMany(u => u.Applications) // Assuming User has a navigation property for Applications
                .HasForeignKey(j => j.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading delete when User is deleted

            // Job -> Employer (One-to-Many) (Employer is a User)
            modelBuilder.Entity<Job>()
    .HasOne(j => j.Employer)
    .WithMany(u => u.Jobs)
    .HasForeignKey(j => j.EmployerId)
    .OnDelete(DeleteBehavior.Restrict);


            // Seed roles (Admin, Employer, JobSeeker)
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Name = "Employer", NormalizedName = "EMPLOYER" },
                new IdentityRole { Name = "JobSeeker", NormalizedName = "JOBSEEKER" }
            );

        }
    }
}
