// Models/AdminEditUserViewModel.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace findmejob.Models
{
    public class AdminEditUserViewModel
    {
        public string Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        public bool IsVerified { get; set; }
        public List<string> CurrentRoles { get; set; } = new List<string>();
        public List<string> SelectedRoles { get; set; } = new List<string>();
        public List<string> AllRoles { get; set; } = new List<string>();
    }
}