using BookstoreApplication.Models;
using BookstoreApplication.Repo;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BookstoreApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookRepository _bookRepository;

        public BooksController(BookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        // GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookRepository.GetAllAsync();
            return Ok(books);
        }

        // GET api/books/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        // POST api/books
        [HttpPost]
        public async Task<IActionResult> Post(Book book)
        {
            var authorExists = await _bookRepository.AuthorExistsAsync(book.AuthorId);
            if (!authorExists)
            {
                return BadRequest();
            }

            var publisherExists = await _bookRepository.PublisherExistsAsync(book.PublisherId);
            if (!publisherExists)
            {
                return BadRequest();
            }

            var createdBook = await _bookRepository.AddAsync(book);
            return Ok(createdBook);
        }

        // PUT api/books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Book book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            var existingBook = await _bookRepository.GetByIdAsync(id);
            if (existingBook == null)
            {
                return NotFound();
            }

            var authorExists = await _bookRepository.AuthorExistsAsync(book.AuthorId);
            if (!authorExists)
            {
                return BadRequest();
            }

            var publisherExists = await _bookRepository.PublisherExistsAsync(book.PublisherId);
            if (!publisherExists)
            {
                return BadRequest();
            }

            var updatedBook = await _bookRepository.UpdateAsync(book);
            return Ok(updatedBook);
        }

        // DELETE api/books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            await _bookRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
