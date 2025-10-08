using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using BookStoreApi.Models;
using BookStoreApi.DTO;
using BookStoreApi.Services;
using Microsoft.AspNetCore.Authorization;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, IMapper mapper, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 5,
            [FromQuery] string? title = null, [FromQuery] string? author = null)
        {
            var pagedBooks = await _bookService.GetPagedBooksAsync(page, pageSize, title, author);
            return Ok(pagedBooks);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            _logger.LogInformation("Fetching book with ID: {Id}", id);
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Book with ID {Id} not found", id);
                return NotFound();
            }
            return Ok(_mapper.Map<BookStoreApi.DTO.BookDto>(book));
        }
        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBook dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid book data provided");
                return BadRequest(ModelState);
            }

            var book = _mapper.Map<Book>(dto);
            try
            {
                await _bookService.CreateAsync(book);
                _logger.LogInformation("Book created: {Title}", book.Title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating book: {Title}", book.Title);
                throw;
            }

            return CreatedAtAction(nameof(Get),
                new { id = book.Id },
                _mapper.Map<BookStoreApi.DTO.BookDto>(book));
        }
            
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBook dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid update data for book ID: {Id}", id);
                return BadRequest(ModelState);
            }

            var book = _mapper.Map<Book>(dto);
            var updated = await _bookService.UpdateAsync(id, book);
            if (updated == null)
            {
                _logger.LogWarning("Book with ID {Id} not found for update", id);
                return NotFound();
            }

            _logger.LogInformation("Book with ID {Id} updated successfully", id);
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Book with ID {Id} not found for deletion", id);
                return NotFound();
            }

            _logger.LogInformation("Book with ID {Id} deleted successfully", id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            _logger.LogInformation("Searching books with name containing: {Name}", name);
            var books = await _bookService.SearchByNameAsync(name);
            return Ok(_mapper.Map<IEnumerable<BookStoreApi.DTO.BookDto>>(books));
        }
        
        [HttpGet("crash")]  
        public IActionResult Crash()
        {
            // exception
            throw new InvalidOperationException("This is a test exception from /api/Books/crash");
        }

    }
}
