using BookstoreApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApplication.Repo
{
    public class PublisherRepository
    {
        private readonly AppDbContext _context;

        public PublisherRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Publisher>> GetAllAsync()
        {
            return await _context.Publisher.ToListAsync();
        }

        public async Task<Publisher?> GetByIdAsync(int id)
        {
            return await _context.Publisher.FindAsync(id);
        }

        public async Task<Publisher> AddAsync(Publisher publisher)
        {
            _context.Publisher.Add(publisher);
            await _context.SaveChangesAsync();
            return publisher;
        }

        public async Task<Publisher> UpdateAsync(Publisher publisher)
        {
            _context.Entry(publisher).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return publisher;
        }

        public async Task DeleteAsync(int id)
        {
            var publisher = await _context.Publisher.FindAsync(id);
            if (publisher != null)
            {
                var books = await _context.Books.Where(book => book.PublisherId == id).ToListAsync();
                _context.Books.RemoveRange(books);
                
                _context.Publisher.Remove(publisher);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Publisher.AnyAsync(publisher => publisher.Id == id);
        }
    }
}