using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BlogSystem.Model
{
    public class ApplicationUser:IdentityUser
    {
        // public int ApplicationUserId { get; set; } IdentityUser already has Id property
        [Display(Name = "First Name", Prompt = "Enter your first name")]
        public string FirstName { get; set; } = string.Empty;
        [Display(Name = "Last Name", Prompt = "Enter your last name")]
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";

        
        [Display(Name = "Author", Prompt = "Select an author")]
        public Author? Author { get; set; }
    }
}
