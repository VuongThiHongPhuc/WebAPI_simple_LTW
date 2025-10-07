using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;

namespace WebAPI_simple.Models.DTO
{
    public class AddBookRequestDTO
    {
        [Required(ErrorMessage = "Tiêu đề sách là bắt buộc.")]
        [MinLength(10, ErrorMessage = "Tiêu đề phải có ít nhất 10 ký tự.")]
        // Bài tập 1: Không chứa ký tự đặc biệt 
        [RegularExpression(@"^[a-zA-Z0-9\s.,'""!?()-]+$", ErrorMessage = "Tiêu đề sách không được chứa ký tự đặc biệt.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mô tả sách là bắt buộc.")]
        public string Description { get; set; } = string.Empty;

        public bool IsRead { get; set; }
        public DateTime? DateRead { get; set; }

        [Range(0, 5, ErrorMessage = "Đánh giá phải nằm trong khoảng từ 0 đến 5.")]
        public int? Rate { get; set; }

        public string Genre { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public DateTime DateAdded { get; set; }

        [Required(ErrorMessage = "ID Nhà xuất bản là bắt buộc.")]
        public int PublisherID { get; set; }

        public List<int> AuthorIds { get; set; } = new List<int>();
    }
}