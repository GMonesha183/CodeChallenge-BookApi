using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookApi.Models;
using BookApi.Interfaces;
using BookApi.DTOs;
using Microsoft.AspNetCore.Authorization;
namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _repo;

        public BookController(IBookRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = _repo.GetAll();
            return Ok(books);
        }

        [HttpGet("{isbn}")]
        public IActionResult GetBookByIsbn(string isbn)
        {
            try
            {
                var book = _repo.GetByIsbn(isbn);
                return Ok(book);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = $"Book with ISBN {isbn} not found" });
            }
        }

        [HttpPost]
        public ActionResult<Book> AddBook([FromBody] BookDTO dto)
        {
            if(!ModelState.IsValid)
            
                return BadRequest(ModelState);
            var book = new Book
            {
                ISBN = dto.ISBN,
                Title = dto.Title,
                Author = dto.Author,
                PublicationYear = dto.PublicationYear
            };

            var createdBook = _repo.Add(book);
            return CreatedAtAction(nameof(GetBookByIsbn), new { isbn = createdBook.ISBN }, createdBook);
        }

        [HttpPut("{isbn}")]
        public ActionResult<Book> UpdateBook(string isbn, [FromBody] BookDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var updatedBook = new Book
                {
                    ISBN = isbn,
                    Title = dto.Title,
                    Author = dto.Author,
                    PublicationYear = dto.PublicationYear
                };
                var book = _repo.Update(isbn, updatedBook);
                return Ok(book);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = $"Book with ISBN {isbn} not found" });
            }
        }

        [HttpDelete("{isbn}")]
        public IActionResult DeleteBook(string isbn)
        {
            try
            {
                _repo.Delete(isbn);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = $"Book with ISBN {isbn} not found" });
            }
        }
    }
}
