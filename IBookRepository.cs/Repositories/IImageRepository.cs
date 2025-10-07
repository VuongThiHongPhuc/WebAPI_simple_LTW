
using WebAPI_simple.Models.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI_simple.Repositories 
{
    public interface IImageRepository
    {
        Task<Image> Upload(Image image);
        Task<List<Image>> GetAllInfoImages();
        Task<(byte[] fileBytes, string contentType, string fileName)> DownloadFile(int id);
    }
}
