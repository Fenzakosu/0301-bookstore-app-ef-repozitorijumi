using BookstoreApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApplication.Repo
{
    public class AwardRepository
    {
        private readonly AppDbContext _context;

        public AwardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Award>> GetAllAsync()
        {
            return await _context.Awards.ToListAsync();
        }

        public async Task<Award?> GetByIdAsync(int id)
        {
            return await _context.Awards.FindAsync(id);
        }

        public async Task<Award> AddAsync(Award award)
        {
            _context.Awards.Add(award);
            await _context.SaveChangesAsync();
            return award;
        }

        public async Task<Award> UpdateAsync(Award award)
        {
            _context.Entry(award).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return award;
        }

        public async Task DeleteAsync(int id)
        {
            var award = await _context.Awards.FindAsync(id);
            if (award != null)
            {
                _context.Awards.Remove(award);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Award>> GetAwardsWithAuthorsAsync()
        {
            return await _context.Awards
                .Include(award => award.AuthorAwards)
                .ThenInclude(authorAward => authorAward.Author)
                .ToListAsync();
        }

        public async Task<Award?> GetAwardWithAuthorsAsync(int id)
        {
            return await _context.Awards
                .Include(award => award.AuthorAwards)
                .ThenInclude(authorAward => authorAward.Author)
                .FirstOrDefaultAsync(award => award.Id == id);
        }
    }
}