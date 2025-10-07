using Microsoft.AspNetCore.Mvc;
using WebAPI_simple.Models.DTO;
using WebAPI_simple.Repositories;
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
    public class PublishersController : ControllerBase
    {
        private readonly IPublisherRepository _publisherRepository;

        public PublishersController(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }

        [HttpGet("get-all-publisher")]
        public async Task<IActionResult> GetAllPublishers()
        {
            var publishers = await _publisherRepository.GetAllPublishers();
            return Ok(publishers);
        }

        [HttpGet("get-publisher-by-id/{id}")]
        public async Task<IActionResult> GetPublisherById([FromRoute] int id)
        {
            var publisher = await _publisherRepository.GetPublisherById(id);
            if (publisher == null)
            {
                return NotFound();
            }
            return Ok(publisher);
        }

        [HttpGet("get-publisher-books-authors/{id}")]
        public async Task<IActionResult> GetPublisherWithBooksAndAuthors([FromRoute] int id)
        {
            var publisher = await _publisherRepository.GetPublisherWithBooksAndAuthors(id);
            if (publisher == null)
            {
                return NotFound();
            }
            return Ok(publisher);
        }

        [HttpPost]
        public async Task<IActionResult> AddPublisher([FromBody] AddPublisherRequestDTO addPublisherRequestDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var publisherDomainModel = await _publisherRepository.AddPublisher(addPublisherRequestDTO);
                return Ok(publisherDomainModel);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("name", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPut("update-publisher-by-id/{id}")]
        public async Task<IActionResult> UpdatePublisherById(int id, [FromBody] AddPublisherRequestDTO publisherDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedPublisherDomain = await _publisherRepository.UpdatePublisherById(id, publisherDTO);
                if (updatedPublisherDomain == null)
                {
                    return NotFound();
                }
                return Ok(updatedPublisherDomain);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("name", ex.Message);
                return BadRequest(ModelState);
            }
        }

        // Bài tập 7: Xử lý lỗi khi xóa Publisher có sách liên quan
        [HttpDelete("delete-publisher-by-id/{id}")]
        public async Task<IActionResult> DeletePublisherById(int id)
        {
            try
            {
                var deletedPublisherDomain = await _publisherRepository.DeletePublisherById(id);
                if (deletedPublisherDomain == null)
                {
                    return NotFound();
                }
                return Ok(deletedPublisherDomain);
            }
            catch (InvalidOperationException ex) 
            {
                ModelState.AddModelError("Id", ex.Message); // Thêm lỗi vào ModelState
                return BadRequest(ModelState);
            }
        }
    }
}