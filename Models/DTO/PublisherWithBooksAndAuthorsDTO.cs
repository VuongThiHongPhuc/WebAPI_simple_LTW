using System.Collections.Generic;

namespace WebAPI_simple.Models.DTO 
{
    public class BookAuthorDetailDTO
    {
        public int BookId { get; set; }
        public string BookName { get; set; } = string.Empty; 
        public List<string> AuthorNames { get; set; } = new List<string>(); 
    }

    public class PublisherWithBooksAndAuthorsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<BookAuthorDetailDTO> Books { get; set; } = new List<BookAuthorDetailDTO>(); 
    }
}