using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WebAPI_simple.Models.Domain 
{
    public class Publisher
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new List<Book>();
    }
}