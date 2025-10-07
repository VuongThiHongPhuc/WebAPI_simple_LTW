using Microsoft.AspNetCore.Mvc;
using WebAPI_simple.Repositories;
using WebAPI_simple.Models.DTO;
using WebAPI_simple.Models.Domain;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System;
using System.Linq;

namespace WebAPI_simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize(Roles = "Writer")]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository _imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var allowExtensions = new string[] { ".jpg", ".jpeg", ".png" };
            if (!allowExtensions.Contains(Path.GetExtension(request.File.FileName).ToLower()))
            {
                ModelState.AddModelError("File", "Unsupported file extension. Only .jpg, .jpeg, .png are allowed.");
            }

            if (request.File.Length > 10 * 1024 * 1024) // 10 MB
            {
                ModelState.AddModelError("File", "File size too big, please upload file <10MB.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var imageDomainModel = new Image
            {
                File = request.File,
                FileExtension = Path.GetExtension(request.File.FileName).ToLower(),
                FileSizeInBytes = request.File.Length,
                FileName = request.FileName,
                FileDescription = request.FileDescription
            };

            await _imageRepository.Upload(imageDomainModel);

            return Ok(imageDomainModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInfoImages()
        {
            var allImages = await _imageRepository.GetAllInfoImages();
            return Ok(allImages);
        }

        [HttpGet("Download/{id}")]
        public async Task<IActionResult> DownloadImage([FromRoute] int id)
        {
            try
            {
                var result = await _imageRepository.DownloadFile(id);
                return File(result.fileBytes, result.contentType, result.fileName);
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}