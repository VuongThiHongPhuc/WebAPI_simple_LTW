using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI_simple.Data;
using WebAPI_simple.Models.Domain;

namespace WebAPI_simple.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AppDbContext _dbContext;

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment,
                                    IHttpContextAccessor httpContextAccessor,
                                    AppDbContext dbContext)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _dbContext = dbContext;
        }

        public async Task<Image> Upload(Image image)
        {
            var uploadPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Images");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var localFilePath = Path.Combine(uploadPath, $"{image.FileName}{image.FileExtension}");

            using var stream = new FileStream(localFilePath, FileMode.Create);
            await image.File.CopyToAsync(stream);

            var baseUrl = $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}";
            var pathBase = _httpContextAccessor.HttpContext?.Request.PathBase.Value ?? string.Empty;
            var urlFilePath = $"{baseUrl}{pathBase}/Images/{image.FileName}{image.FileExtension}";
            image.FilePath = urlFilePath;

            await _dbContext.Images.AddAsync(image);
            await _dbContext.SaveChangesAsync();

            return image;
        }

        public async Task<List<Image>> GetAllInfoImages()
        {
            return await _dbContext.Images.ToListAsync();
        }

        public async Task<(byte[] fileBytes, string contentType, string fileName)> DownloadFile(int id)
        {
            var imageDomain = await _dbContext.Images.FirstOrDefaultAsync(x => x.Id == id);

            if (imageDomain == null)
            {
                throw new FileNotFoundException("File not found in database.");
            }

            // Đảm bảo đường dẫn vật lý được xây dựng khớp với cách lưu trữ
            var uploadPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Images");
            var physicalFilePath = Path.Combine(uploadPath, $"{imageDomain.FileName}{imageDomain.FileExtension}");

            if (!File.Exists(physicalFilePath))
            {
                throw new FileNotFoundException($"File not found on server: {physicalFilePath}");
            }

            var fileBytes = await File.ReadAllBytesAsync(physicalFilePath);

            var contentType = GetContentType(imageDomain.FileExtension);

            return (fileBytes, contentType, $"{imageDomain.FileName}{imageDomain.FileExtension}");
        }

        private string GetContentType(string fileExtension)
        {
            return fileExtension.ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                ".doc" or ".docx" => "application/msword",
                _ => "application/octet-stream",
            };
        }
    }
}