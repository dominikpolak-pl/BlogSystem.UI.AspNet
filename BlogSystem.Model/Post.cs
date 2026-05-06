using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BlogSystem.Model
{
    public class Post
    {
        public int PostId { get; set; }
        [Display(Name = "Full Name", Prompt = "Enter the full name of the post")]
        public string FullName { get => $"Post: {Title}"; }
        [Display(Name = "Title", Prompt = "Enter the title of the post")]
        public string Title { get; set; } = string.Empty;
        [Display(Name = "Content", Prompt = "Enter the content of the post")]
        [DataType(DataType.MultilineText)]
        public string Content { get; set; } = string.Empty;

        
        public int AuthorId { get; set; }
        [Display(Name = "Author", Prompt = "Select an author for this post")]
        [ForeignKey("AuthorId")]
        public Author? Author { get; set; }
    }
}
