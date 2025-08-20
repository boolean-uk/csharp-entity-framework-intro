using exercise.webapi.Data;
using exercise.webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.webapi.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        DataContext _db;

        public AuthorRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Author>> GetAllAuthors()
        {
            return await _db.Authors
                .Include(a => a.Books)
                .ThenInclude(b => b.Publisher)
                .ToListAsync();
        }

        public async Task<Author?> GetAuthor(int id)
        {
            var entity = _db.Authors.Where(a => a.Id == id)
                .Include(a => a.Books)
                .ThenInclude(b => b.Publisher)
                .FirstOrDefaultAsync();

            if (entity is null)
            {
                return null;
            }

            return await entity;
        }
    }
}
