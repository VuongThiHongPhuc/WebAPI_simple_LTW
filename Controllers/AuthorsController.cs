using Microsoft.AspNetCore.Mvc;
using WebAPI_simple.Models.DTO;
using WebAPI_simple.Repositories; // <-- Đảm bảo dòng này chính xác
using WebAPI_simple.Models.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System;

namespace WebAPI_simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository; // <-- Đảm bảo là IAuthorRepository

        public AuthorsController(IAuthorRepository authorRepository) // <-- Đảm bảo là IAuthorRepository
        {
            _authorRepository = authorRepository;
        }

        [HttpGet("get-all-author")]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await _authorRepository.GetAllAuthors();
            return Ok(authors);
        }

        [HttpGet("get-author-by-id/{id}")]
        public async Task<IActionResult> GetAuthorById([FromRoute] int id)
        {
            var author = await _authorRepository.GetAuthorById(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        [HttpPost]
        public async Task<IActionResult> AddAuthor([FromBody] AddAuthorRequestDTO addAuthorRequestDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var authorDomainModel = await _authorRepository.AddAuthor(addAuthorRequestDTO);
            return Ok(authorDomainModel);
        }

        [HttpPut("update-author-by-id/{id}")]
        public async Task<IActionResult> UpdateAuthorById(int id, [FromBody] AddAuthorRequestDTO authorDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var updatedAuthorDomain = await _authorRepository.UpdateAuthorById(id, authorDTO);
            if (updatedAuthorDomain == null)
            {
                return NotFound();
            }
            return Ok(updatedAuthorDomain);
        }

        [HttpDelete("delete-author-by-id/{id}")]
        public async Task<IActionResult> DeleteAuthorById(int id)
        {
            try
            {
                var deletedAuthorDomain = await _authorRepository.DeleteAuthorById(id);
                if (deletedAuthorDomain == null)
                {
                    return NotFound();
                }
                return Ok(deletedAuthorDomain);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Id", ex.Message);
                return BadRequest(ModelState);
            }
        }
    }
}