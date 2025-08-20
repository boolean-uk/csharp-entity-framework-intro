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

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _db.Authors.Include(b => b.Books).ToListAsync();
        }

        public async Task<Author> GetByIdAsync(int id)
        {
            return await _db.Authors.Include(b => b.Books).FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
