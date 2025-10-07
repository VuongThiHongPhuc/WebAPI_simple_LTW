using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI_simple.CustomActionFilters;
using WebAPI_simple.Models.Domain;
using WebAPI_simple.Models.DTO;
using WebAPI_simple.Repositories;

namespace WebAPI_simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookRepository bookRepository, ILogger<BooksController> logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        [HttpGet("get-all-books")]
        public async Task<IActionResult> GetAllBooks([FromQuery] GetAllBooksQueryDto queryDto)
        {
            _logger.LogInformation("GetAllBooks API endpoint was hit.");
            //  Truyền từng tham số riêng lẻ từ queryDto vào Repository
            var allBooks = await _bookRepository.GetAllBooks(
                queryDto.FilterOn,
                queryDto.FilterQuery,
                queryDto.SortBy,
                queryDto.IsAscending,
                queryDto.PageNumber,
                queryDto.PageSize);
            _logger.LogInformation($"Returned {allBooks.Count} books.");
            return Ok(allBooks);
        }

        [HttpGet("get-book-by-id/{id}")]
        public async Task<IActionResult> GetBookById([FromRoute] int id)
        {
            _logger.LogInformation($"GetBookById API endpoint was hit with ID: {id}");
            var bookWithIdDTO = await _bookRepository.GetBookById(id);
            if (bookWithIdDTO == null)
            {
                _logger.LogWarning($"Book with ID: {id} not found.");
                return NotFound();
            }
            _logger.LogInformation($"Returned book with ID: {id}.");
            return Ok(bookWithIdDTO);
        }

        [HttpPost("add-book")]
        [ValidateModel]
        public async Task<IActionResult> AddBook([FromBody] AddBookRequestDTO addBookRequestDTO)
        {
            _logger.LogInformation("AddBook API endpoint was hit.");
            try
            {
                var bookDomainModel = await _bookRepository.AddBook(addBookRequestDTO);
                _logger.LogInformation($"New book added with ID: {bookDomainModel.Id}");
                return Ok(bookDomainModel);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                _logger.LogError($"Error adding book: {ex.Message}");
                return BadRequest(ModelState);
            }
        }

        [HttpPut("update-book-by-id/{id}")]
        [ValidateModel]
        public async Task<IActionResult> UpdateBookById(int id, [FromBody] AddBookRequestDTO bookDTO)
        {
            _logger.LogInformation($"UpdateBookById API endpoint was hit for ID: {id}");
            try
            {
                var updatedBookDomain = await _bookRepository.UpdateBookById(id, bookDTO);
                if (updatedBookDomain == null)
                {
                    _logger.LogWarning($"Book with ID: {id} not found for update.");
                    return NotFound();
                }
                _logger.LogInformation($"Book with ID: {id} updated.");
                return Ok(updatedBookDomain);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                _logger.LogError($"Error updating book: {ex.Message}");
                return BadRequest(ModelState);
            }
        }

        [HttpDelete("delete-book-by-id/{id}")]
        public async Task<IActionResult> DeleteBookById(int id)
        {
            _logger.LogInformation($"DeleteBookById API endpoint was hit for ID: {id}");
            var deletedBookDomain = await _bookRepository.DeleteBookById(id);
            if (deletedBookDomain == null)
            {
                _logger.LogWarning($"Book with ID: {id} not found for deletion.");
                return NotFound();
            }
            _logger.LogInformation($"Book with ID: {id} deleted.");
            return Ok(deletedBookDomain);
        }
    }
}