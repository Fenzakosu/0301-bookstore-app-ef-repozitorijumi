using BookstoreApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApplication.Repo
{
    public class AuthorRepository
    {
        private readonly AppDbContext _context;

        public AuthorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Author.ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Author.FindAsync(id);
        }

        public async Task<Author> AddAsync(Author author)
        {
            _context.Author.Add(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<Author> UpdateAsync(Author author)
        {
            _context.Entry(author).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _context.Author.FindAsync(id);
            if (author != null)
            {
                _context.Author.Remove(author);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Author>> GetAuthorsWithAwardsAsync()
        {
            return await _context.Author
                .Include(author => author.AuthorAwards)
                .ThenInclude(authorAward => authorAward.Award)
                .ToListAsync();
        }

        public async Task<Author?> GetAuthorWithAwardsAsync(int id)
        {
            return await _context.Author
                .Include(author => author.AuthorAwards)
                .ThenInclude(authorAward => authorAward.Award)
                .FirstOrDefaultAsync(author => author.Id == id);
        }
    }
}