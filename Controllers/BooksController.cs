using BookVerse.SolidApi.Models;
using BookVerse.SolidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookVerse.SolidApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;

        public BooksController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _bookService.GetAllBooks();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
                return NotFound(new { message = "Kitap bulunamadı." });
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Book book)
        {
            if (book == null) return BadRequest();
            _bookService.AddBook(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Book book)
        {
            var existing = _bookService.GetBookById(id);
            if (existing == null)
                return NotFound(new { message = "Güncellenecek kitap bulunamadı." });

            book.Id = id;
            _bookService.UpdateBook(book);
            return Ok(book);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _bookService.GetBookById(id);
            if (existing == null)
                return NotFound(new { message = "Silinecek kitap bulunamadı." });

            _bookService.DeleteBook(id);
            return Ok(new { message = "Kitap silindi." });
        }
    }
}
