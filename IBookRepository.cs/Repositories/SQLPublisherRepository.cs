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
    public class SQLPublisherRepository : IPublisherRepository
    {
        private readonly AppDbContext _dbContext;

        public SQLPublisherRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> IsPublisherNameUnique(string name, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !await _dbContext.Publishers.AnyAsync(p => p.Name.ToLower() == name.ToLower() && p.Id != excludeId.Value);
            }
            else
            {
                return !await _dbContext.Publishers.AnyAsync(p => p.Name.ToLower() == name.ToLower());
            }
        }

        public async Task<Publisher> AddPublisher(AddPublisherRequestDTO addPublisherRequestDTO)
        {
            if (!await IsPublisherNameUnique(addPublisherRequestDTO.Name))
            {
                throw new InvalidOperationException("Tên nhà xuất bản đã tồn tại.");
            }

            var publisherDomainModel = new Publisher
            {
                Name = addPublisherRequestDTO.Name
            };
            await _dbContext.Publishers.AddAsync(publisherDomainModel);
            await _dbContext.SaveChangesAsync();
            return publisherDomainModel;
        }

        public async Task<Publisher?> UpdatePublisherById(int id, AddPublisherRequestDTO publisherDTO)
        {
            var publisherDomain = await _dbContext.Publishers.FirstOrDefaultAsync(p => p.Id == id);
            if (publisherDomain != null)
            {
                if (!await IsPublisherNameUnique(publisherDTO.Name, id))
                {
                    throw new InvalidOperationException("Tên nhà xuất bản đã tồn tại.");
                }

                publisherDomain.Name = publisherDTO.Name;
                await _dbContext.SaveChangesAsync();
                return publisherDomain;
            }
            return null;
        }

        // Bài tập 7
        public async Task<Publisher?> DeletePublisherById(int id)
        {
            var publisherDomain = await _dbContext.Publishers
                                                .Include(p => p.Books) 
                                                .FirstOrDefaultAsync(p => p.Id == id);
            if (publisherDomain != null)
            {
                if (publisherDomain.Books.Any()) 
                {
                    throw new InvalidOperationException($"Không thể xóa nhà xuất bản vì có {publisherDomain.Books.Count} cuốn sách đang tham chiếu.");
                }

                _dbContext.Publishers.Remove(publisherDomain);
                await _dbContext.SaveChangesAsync();
                return publisherDomain;
            }
            return null;
        }

        public async Task<List<PublisherDTO>> GetAllPublishers()
        {
            var publishersDomain = await _dbContext.Publishers.ToListAsync();
            var publishersDTO = publishersDomain.Select(publisher => new PublisherDTO
            {
                Id = publisher.Id,
                Name = publisher.Name
            }).ToList();
            return publishersDTO;
        }

        public async Task<PublisherDTO?> GetPublisherById(int id)
        {
            var publisherDomain = await _dbContext.Publishers
                                                .FirstOrDefaultAsync(p => p.Id == id);
            if (publisherDomain == null)
            {
                return null;
            }
            var publisherDTO = new PublisherDTO
            {
                Id = publisherDomain.Id,
                Name = publisherDomain.Name
            };
            return publisherDTO;
        }

        public async Task<PublisherWithBooksAndAuthorsDTO?> GetPublisherWithBooksAndAuthors(int id)
        {
            var publisherDomain = await _dbContext.Publishers
                .Include(p => p.Books)
                    .ThenInclude(b => b.Book_Authors)
                        .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (publisherDomain == null)
            {
                return null;
            }

            var publisherWithBooksAndAuthorsDTO = new PublisherWithBooksAndAuthorsDTO
            {
                Id = publisherDomain.Id,
                Name = publisherDomain.Name,
                Books = publisherDomain.Books.Select(b => new BookAuthorDetailDTO
                {
                    BookId = b.Id,
                    BookName = b.Title,
                    AuthorNames = b.Book_Authors.Select(ba => ba.Author.FullName).ToList()
                }).ToList()
            };

            return publisherWithBooksAndAuthorsDTO;
        }
    }
}