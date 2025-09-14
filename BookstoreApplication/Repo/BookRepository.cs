using BookstoreApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApplication.Repo
{
    public class BookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(book => book.Author)
                .Include(book => book.Publisher)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(book => book.Author)
                .Include(book => book.Publisher)
                .FirstOrDefaultAsync(book => book.Id == id);
        }

        public async Task<Book> AddAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            
            return await GetByIdAsync(book.Id) ?? book;
        }

        public async Task<Book> UpdateAsync(Book book)
        {
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return await GetByIdAsync(book.Id) ?? book;
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> AuthorExistsAsync(int authorId)
        {
            return await _context.Author.AnyAsync(author => author.Id == authorId);
        }

        public async Task<bool> PublisherExistsAsync(int publisherId)
        {
            return await _context.Publisher.AnyAsync(publisher => publisher.Id == publisherId);
        }
    }
}