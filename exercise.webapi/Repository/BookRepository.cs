using exercise.webapi.Data;
using exercise.webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.webapi.Repository
{
    public class BookRepository: IBookRepository
    {
        DataContext _db;
        
        public BookRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _db.Books.Include(b => b.Author).ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book> UpdateAsync(int id, Book model)
        {
            var entity = await _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
            await _db.SaveChangesAsync();
            return model;
        }

        public async Task<Book> DeleteAsync(int id)
        {
            var entity = await _db.Books.FindAsync(id);
            _db.Books.Remove(entity);


            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<Book> AddAsync(Book entity)
        {
            await _db.Books.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }
    }
}
