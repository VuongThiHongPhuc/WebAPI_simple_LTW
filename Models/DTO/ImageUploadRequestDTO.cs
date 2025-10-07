using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; 
namespace WebAPI_simple.Models.DTO 
{
    public class ImageUploadRequestDTO
    {
        [Required(ErrorMessage = "File là bắt buộc.")]
        public IFormFile File { get; set; } = null!;
        [Required(ErrorMessage = "Tên file là bắt buộc.")]
        public string FileName { get; set; } = string.Empty;
        public string? FileDescription { get; set; }
    }
}