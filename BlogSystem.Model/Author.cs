using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BlogSystem.Model
{
    public class Author
    {
        public int AuthorId { get; set; }
        [Display(Name = "First Name", Prompt = "Enter the author's first name")]
        public string FirstName { get; set; } = string.Empty;
        [Display(Name = "Last Name", Prompt = "Enter the author's last name")]
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";

        [Display(Name = "Application User ID", Prompt = "Enter the application user ID for this author")]
        public string ApplicationUserId { get; set; } = null!;
        [ForeignKey("ApplicationUserId")]
        [Display(Name = "Application User", Prompt = "Select an application user")]
        public ApplicationUser ApplicationUser { get; set; }
        [Display(Name = "Posts", Prompt = "Select posts for this author")]
        public ICollection<Post> Posts { get; set; } = new HashSet<Post>();
    }
}
