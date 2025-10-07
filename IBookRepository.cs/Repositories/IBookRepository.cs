using System.Collections.Generic;
using WebAPI_simple.Models.Domain;
using WebAPI_simple.Models.DTO;
using System.Threading.Tasks;

namespace WebAPI_simple.Repositories
{
    public interface IBookRepository
    {
        
        Task<List<BookWithAuthorAndPublisherDTO>> GetAllBooks(
            string? filterOn = null,
            string? filterQuery = null,
            string? sortBy = null,
            bool isAscending = true,
            int pageNumber = 1,
            int pageSize = 1000);

        Task<BookWithAuthorAndPublisherDTO?> GetBookById(int id);
        Task<Book> AddBook(AddBookRequestDTO addBookRequestDTO);
        Task<Book?> UpdateBookById(int id, AddBookRequestDTO bookDTO);
        Task<Book?> DeleteBookById(int id);
        Task<bool> PublisherExists(int publisherId);
        Task<bool> AuthorExists(int authorId);
        Task<bool> BookAuthorRelationshipExists(int bookId, int authorId);
        Task<bool> IsBookTitleUniqueForPublisher(string title, int publisherId, int? excludeBookId = null);
    }
}