// Models/ViewApplicantViewModel.cs
namespace findmejob.Models
{
    public class ViewApplicantViewModel
    {
        public ApplicationUser User { get; set; }
        public List<JobApplication> Applications { get; set; }
    }
}