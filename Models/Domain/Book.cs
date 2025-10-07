using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;


namespace WebAPI_simple.Models.Domain 
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime? DateRead { get; set; }
        public int? Rate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public DateTime DateAdded { get; set; }

        public int PublisherID { get; set; }
        public Publisher Publisher { get; set; } = null!;

        public List<Book_Author> Book_Authors { get; set; } = new List<Book_Author>(); 
    }
}