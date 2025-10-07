namespace WebAPI_simple.Models.DTO
{
    public class GetAllBooksQueryDto
    {
        public string? FilterOn { get; set; } 
        public string? FilterQuery { get; set; } 

        public string? SortBy { get; set; } // Tên thuộc tính để sắp xếp
        public bool IsAscending { get; set; } = true; // Sắp xếp tăng dần (true) hay giảm dần (false)

        public int PageNumber { get; set; } = 1; // Số trang hiện tại 
        public int PageSize { get; set; } = 10; // Số lượng mục trên mỗi trang 
    }
}