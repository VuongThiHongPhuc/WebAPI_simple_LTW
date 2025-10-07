using System.Collections.Generic;
using WebAPI_simple.Models.Domain;
using WebAPI_simple.Models.DTO;
using System.Threading.Tasks;

namespace WebAPI_simple.Repositories 
{
    public interface IAuthorRepository
    {
        Task<List<AuthorDTO>> GetAllAuthors();
        Task<AuthorDTO?> GetAuthorById(int id);
        Task<Author> AddAuthor(AddAuthorRequestDTO addAuthorRequestDTO);
        Task<Author?> UpdateAuthorById(int id, AddAuthorRequestDTO authorDTO);
        Task<Author?> DeleteAuthorById(int id);
    }
}