using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using WebAPI_simple.Data;
using WebAPI_simple.Models.Domain;
using WebAPI_simple.Models.DTO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System; 

namespace WebAPI_simple.Repositories 
{
    public class SQLBookRepository : IBookRepository
    {
        private readonly AppDbContext _dbContext;
        private const int MAX_BOOKS_PER_AUTHOR = 20; // Bài tập 10
        private const int MAX_BOOKS_PER_PUBLISHER_PER_YEAR = 100; // Bài tập 11

        public SQLBookRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> PublisherExists(int publisherId)
        {
            return await _dbContext.Publishers.AnyAsync(p => p.Id == publisherId);
        }

        public async Task<bool> AuthorExists(int authorId)
        {
            return await _dbContext.Authors.AnyAsync(a => a.Id == authorId);
        }

        public async Task<bool> BookAuthorRelationshipExists(int bookId, int authorId)
        {
            return await _dbContext.Books_Authors.AnyAsync(ba => ba.BookId == bookId && ba.AuthorId == authorId);
        }

        public async Task<bool> IsBookTitleUniqueForPublisher(string title, int publisherId, int? excludeBookId = null)
        {
            if (excludeBookId.HasValue)
            {
                return !await _dbContext.Books.AnyAsync(b => b.Title.ToLower() == title.ToLower() && b.PublisherID == publisherId && b.Id != excludeBookId.Value);
            }
            else
            {
                return !await _dbContext.Books.AnyAsync(b => b.Title.ToLower() == title.ToLower() && b.PublisherID == publisherId);
            }
        }
        public async Task<List<BookWithAuthorAndPublisherDTO>> GetAllBooks(
            string? filterOn = null,
            string? filterQuery = null,
            string? sortBy = null,
            bool isAscending = true,
            int pageNumber = 1,
            int pageSize = 1000)
        {
            var booksDomain = _dbContext.Books
                .Include(b => b.Publisher)
                .Include(b => b.Book_Authors)
                    .ThenInclude(ba => ba.Author)
                .AsQueryable();

            // 1. Filtering (Lọc)
            if (!string.IsNullOrWhiteSpace(filterOn) && !string.IsNullOrWhiteSpace(filterQuery))
            {
                if (filterOn.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    booksDomain = booksDomain.Where(b => b.Title.Contains(filterQuery));
                }
                else if (filterOn.Equals("Genre", StringComparison.OrdinalIgnoreCase))
                {
                    booksDomain = booksDomain.Where(b => b.Genre.Contains(filterQuery));
                }
                // Thêm các điều kiện lọc khác nếu cần (ví dụ: Description, PublisherName)
            }

            // 2. Sorting (Sắp xếp)
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                if (sortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    booksDomain = isAscending ? booksDomain.OrderBy(b => b.Title) : booksDomain.OrderByDescending(b => b.Title);
                }
                else if (sortBy.Equals("DateAdded", StringComparison.OrdinalIgnoreCase))
                {
                    booksDomain = isAscending ? booksDomain.OrderBy(b => b.DateAdded) : booksDomain.OrderByDescending(b => b.DateAdded);
                }
                // Thêm các điều kiện sắp xếp khác nếu cần (ví dụ: Genre, Rate)
            }

            // 3. Pagination (Phân trang)
            // Đảm bảo PageNumber và PageSize không nhỏ hơn 1
            var validatedPageNumber = pageNumber < 1 ? 1 : pageNumber;
            var validatedPageSize = pageSize < 1 ? 1 : pageSize; // Giới hạn kích thước trang nếu cần (ví dụ: tối đa 100)

            var skipResults = (validatedPageNumber - 1) * validatedPageSize;
            booksDomain = booksDomain.Skip(skipResults).Take(validatedPageSize);

            var finalBooksList = await booksDomain.ToListAsync();

            var allBooksDTO = finalBooksList.Select(book => new BookWithAuthorAndPublisherDTO()
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                IsRead = book.IsRead,
                DateRead = book.IsRead ? book.DateRead : null,
                Rate = book.IsRead ? book.Rate : null,
                Genre = book.Genre,
                CoverUrl = book.CoverUrl,
                DateAdded = book.DateAdded,
                PublisherName = book.Publisher?.Name,
                AuthorNames = book.Book_Authors?.Select(ba => ba.Author?.FullName).ToList() ?? new List<string>()
            }).ToList();

            return allBooksDTO;
        }

        public async Task<BookWithAuthorAndPublisherDTO?> GetBookById(int id)
        {
            var bookDomain = await _dbContext.Books
                .Include(b => b.Publisher)
                .Include(b => b.Book_Authors)
                    .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (bookDomain == null)
            {
                return null;
            }

            var bookWithIdDTO = new BookWithAuthorAndPublisherDTO()
            {
                Id = bookDomain.Id,
                Title = bookDomain.Title,
                Description = bookDomain.Description,
                IsRead = bookDomain.IsRead,
                DateRead = bookDomain.IsRead ? bookDomain.DateRead : null,
                Rate = bookDomain.IsRead ? bookDomain.Rate : null,
                Genre = bookDomain.Genre,
                CoverUrl = bookDomain.CoverUrl,
                DateAdded = bookDomain.DateAdded,
                PublisherName = bookDomain.Publisher?.Name,
                AuthorNames = bookDomain.Book_Authors?.Select(ba => ba.Author?.FullName).ToList() ?? new List<string>()
            };

            return bookWithIdDTO;
        }

        public async Task<Book> AddBook(AddBookRequestDTO addBookRequestDTO)
        {
            // Bài tập 9: Mỗi Book phải có ít nhất 1 tác giả
            if (addBookRequestDTO.AuthorIds == null || !addBookRequestDTO.AuthorIds.Any())
            {
                throw new InvalidOperationException("Mỗi cuốn sách phải có ít nhất một tác giả.");
            }

            // Bài tập 4: Kiểm tra PublisherID tồn tại
            if (!await PublisherExists(addBookRequestDTO.PublisherID))
            {
                throw new InvalidOperationException("ID Nhà xuất bản không tồn tại.");
            }

            // Bài tập 12: Book.Title không được trùng trong cùng 1 Publisher
            if (!await IsBookTitleUniqueForPublisher(addBookRequestDTO.Title, addBookRequestDTO.PublisherID))
            {
                throw new InvalidOperationException($"Tiêu đề sách '{addBookRequestDTO.Title}' đã tồn tại cho nhà xuất bản này.");
            }

            // Bài tập 11: Một Publisher không được xuất bản nhiều hơn Y cuốn sách trong 1 năm
            var currentYear = addBookRequestDTO.DateAdded.Year;
            var publisherBooksInYear = await _dbContext.Books.CountAsync(b => b.PublisherID == addBookRequestDTO.PublisherID && b.DateAdded.Year == currentYear);
            if (publisherBooksInYear >= MAX_BOOKS_PER_PUBLISHER_PER_YEAR)
            {
                throw new InvalidOperationException($"Nhà xuất bản ID {addBookRequestDTO.PublisherID} đã đạt giới hạn {MAX_BOOKS_PER_PUBLISHER_PER_YEAR} cuốn sách trong năm {currentYear}.");
            }

            // Bài tập 5 và 10: Kiểm tra từng AuthorID tồn tại và giới hạn số sách của tác giả
            foreach (var authorId in addBookRequestDTO.AuthorIds)
            {
                if (!await AuthorExists(authorId))
                {
                    throw new InvalidOperationException($"ID Tác giả {authorId} không tồn tại.");
                }
                var authorBookCount = await _dbContext.Books_Authors.CountAsync(ba => ba.AuthorId == authorId);
                if (authorBookCount >= MAX_BOOKS_PER_AUTHOR)
                {
                    throw new InvalidOperationException($"Tác giả ID {authorId} đã đạt giới hạn {MAX_BOOKS_PER_AUTHOR} cuốn sách.");
                }
            }

            var bookDomainModel = new Book
            {
                Title = addBookRequestDTO.Title,
                Description = addBookRequestDTO.Description,
                IsRead = addBookRequestDTO.IsRead,
                DateRead = addBookRequestDTO.IsRead ? addBookRequestDTO.DateRead : null,
                Rate = addBookRequestDTO.IsRead ? addBookRequestDTO.Rate : null,
                Genre = addBookRequestDTO.Genre,
                CoverUrl = addBookRequestDTO.CoverUrl,
                DateAdded = addBookRequestDTO.DateAdded,
                PublisherID = addBookRequestDTO.PublisherID
            };

            await _dbContext.Books.AddAsync(bookDomainModel);
            await _dbContext.SaveChangesAsync();

            // Bài tập 6: Kiểm tra mối quan hệ Book_Author không bị trùng lặp
            foreach (var authorId in addBookRequestDTO.AuthorIds)
            {
                if (await BookAuthorRelationshipExists(bookDomainModel.Id, authorId))
                {
                    throw new InvalidOperationException($"Tác giả ID {authorId} đã được gán cho sách này.");
                }

                var _book_author = new Book_Author()
                {
                    BookId = bookDomainModel.Id,
                    AuthorId = authorId
                };
                await _dbContext.Books_Authors.AddAsync(_book_author);
            }
            await _dbContext.SaveChangesAsync();

            return bookDomainModel;
        }

        public async Task<Book?> UpdateBookById(int id, AddBookRequestDTO bookDTO)
        {
            var bookDomain = await _dbContext.Books
                .Include(b => b.Book_Authors)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (bookDomain != null)
            {
                // Bài tập 9
                if (bookDTO.AuthorIds == null || !bookDTO.AuthorIds.Any())
                {
                    throw new InvalidOperationException("Mỗi cuốn sách phải có ít nhất một tác giả.");
                }

                // Bài tập 4
                if (!await PublisherExists(bookDTO.PublisherID))
                {
                    throw new InvalidOperationException("ID Nhà xuất bản không tồn tại.");
                }

                // Bài tập 12
                if (!await IsBookTitleUniqueForPublisher(bookDTO.Title, bookDTO.PublisherID, id))
                {
                    throw new InvalidOperationException($"Tiêu đề sách '{bookDTO.Title}' đã tồn tại cho nhà xuất bản này.");
                }

                // Bài tập 11
                if (bookDomain.PublisherID != bookDTO.PublisherID || bookDomain.DateAdded.Year != bookDTO.DateAdded.Year)
                {
                    var currentYear = bookDTO.DateAdded.Year;
                    var publisherBooksInYear = await _dbContext.Books.CountAsync(b => b.PublisherID == bookDTO.PublisherID && b.DateAdded.Year == currentYear && b.Id != id);
                    if (publisherBooksInYear >= MAX_BOOKS_PER_PUBLISHER_PER_YEAR)
                    {
                        throw new InvalidOperationException($"Nhà xuất bản ID {bookDTO.PublisherID} đã đạt giới hạn {MAX_BOOKS_PER_PUBLISHER_PER_YEAR} cuốn sách trong năm {currentYear}.");
                    }
                }

                //  Kiểm tra từng AuthorID tồn tại và giới hạn số sách của tác giả
                foreach (var authorId in bookDTO.AuthorIds)
                {
                    if (!await AuthorExists(authorId))
                    {
                        throw new InvalidOperationException($"ID Tác giả {authorId} không tồn tại.");
                    }
                    var currentAuthorBookCount = await _dbContext.Books_Authors.CountAsync(ba => ba.AuthorId == authorId && ba.BookId != id);
                    if (!bookDomain.Book_Authors.Any(ba => ba.AuthorId == authorId) && currentAuthorBookCount >= MAX_BOOKS_PER_AUTHOR)
                    {
                        throw new InvalidOperationException($"Tác giả ID {authorId} đã đạt giới hạn {MAX_BOOKS_PER_AUTHOR} cuốn sách và không thể gán thêm cho sách mới.");
                    }
                }

                bookDomain.Title = bookDTO.Title;
                bookDomain.Description = bookDTO.Description;
                bookDomain.IsRead = bookDTO.IsRead;
                bookDomain.DateRead = bookDTO.IsRead ? bookDTO.DateRead : null;
                bookDomain.Rate = bookDTO.IsRead ? bookDTO.Rate : null;
                bookDomain.Genre = bookDTO.Genre;
                bookDomain.CoverUrl = bookDTO.CoverUrl;
                bookDomain.DateAdded = bookDTO.DateAdded;
                bookDomain.PublisherID = bookDTO.PublisherID;

                await _dbContext.SaveChangesAsync();

                var existingAuthors = await _dbContext.Books_Authors.Where(ba => ba.BookId == id).ToListAsync();
                _dbContext.Books_Authors.RemoveRange(existingAuthors);

                foreach (var authorId in bookDTO.AuthorIds)
                {
                    if (await BookAuthorRelationshipExists(id, authorId))
                    {
                        throw new InvalidOperationException($"Tác giả ID {authorId} đã được gán cho sách này.");
                    }
                    var _book_author = new Book_Author()
                    {
                        BookId = id,
                        AuthorId = authorId
                    };
                    await _dbContext.Books_Authors.AddAsync(_book_author);
                }

                await _dbContext.SaveChangesAsync();
                return bookDomain;
            }
            return null;
        }

        public async Task<Book?> DeleteBookById(int id)
        {
            var bookDomain = await _dbContext.Books.FirstOrDefaultAsync(n => n.Id == id);

            if (bookDomain != null)
            {
                var existingBookAuthors = await _dbContext.Books_Authors.Where(ba => ba.BookId == id).ToListAsync();
                _dbContext.Books_Authors.RemoveRange(existingBookAuthors);
                await _dbContext.SaveChangesAsync();

                _dbContext.Books.Remove(bookDomain);
                await _dbContext.SaveChangesAsync();
                return bookDomain;
            }
            return null;
        }
    }
}