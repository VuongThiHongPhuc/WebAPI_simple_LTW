using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using WebAPI_simple.Data;
using WebAPI_simple.Models.Domain;
using WebAPI_simple.Models.DTO;
using System.Threading.Tasks;
using System; 

namespace WebAPI_simple.Repositories
{
    public class SQLAuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _dbContext;

        public SQLAuthorRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Author> AddAuthor(AddAuthorRequestDTO addAuthorRequestDTO)
        {
            var authorDomainModel = new Author
            {
                FullName = addAuthorRequestDTO.FullName
            };

            await _dbContext.Authors.AddAsync(authorDomainModel);
            await _dbContext.SaveChangesAsync();
            return authorDomainModel;
        }

        // Bài tập 8
        public async Task<Author?> DeleteAuthorById(int id)
        {
            var authorDomain = await _dbContext.Authors.Include(a => a.Book_Authors) .FirstOrDefaultAsync(a => a.Id == id);
            if (authorDomain != null)
            {
                if (authorDomain.Book_Authors.Any()) 
                {
                    throw new InvalidOperationException($"Không thể xóa tác giả vì có {authorDomain.Book_Authors.Count} cuốn sách đang được gán.");
                }

                _dbContext.Authors.Remove(authorDomain);
                await _dbContext.SaveChangesAsync();
                return authorDomain;
            }
            return null;
        }

        public async Task<List<AuthorDTO>> GetAllAuthors()
        {
            var authorsDomain = await _dbContext.Authors.ToListAsync();
            var authorsDTO = authorsDomain.Select(author => new AuthorDTO
            {
                Id = author.Id,
                FullName = author.FullName
            }).ToList();
            return authorsDTO;
        }

        public async Task<AuthorDTO?> GetAuthorById(int id)
        {
            var authorDomain = await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == id);
            if (authorDomain == null)
            {
                return null;
            }
            var authorDTO = new AuthorDTO
            {
                Id = authorDomain.Id,
                FullName = authorDomain.FullName
            };
            return authorDTO;
        }

        public async Task<Author?> UpdateAuthorById(int id, AddAuthorRequestDTO authorDTO)
        {
            var authorDomain = await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == id);
            if (authorDomain != null)
            {
                authorDomain.FullName = authorDTO.FullName;
                await _dbContext.SaveChangesAsync();
                return authorDomain;
            }
            return null;
        }
    }
}