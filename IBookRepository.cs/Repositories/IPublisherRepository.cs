using System.Collections.Generic;
using WebAPI_simple.Models.Domain;
using WebAPI_simple.Models.DTO;
using System.Threading.Tasks;

namespace WebAPI_simple.Repositories
{
    public interface IPublisherRepository
    {
        Task<List<PublisherDTO>> GetAllPublishers();
        Task<PublisherDTO?> GetPublisherById(int id);
        Task<Publisher> AddPublisher(AddPublisherRequestDTO addPublisherRequestDTO);
        Task<Publisher?> UpdatePublisherById(int id, AddPublisherRequestDTO publisherDTO);
        Task<Publisher?> DeletePublisherById(int id);
        Task<PublisherWithBooksAndAuthorsDTO?> GetPublisherWithBooksAndAuthors(int id);
        Task<bool> IsPublisherNameUnique(string name, int? excludeId = null);
    }
}