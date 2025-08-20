using exercise.webapi.Models;

namespace exercise.webapi.Repository
{
    public interface IBookRepository
    {
        public Task<IEnumerable<Book>> GetAllAsync();
        public Task<Book> GetByIdAsync(int id);
        public Task<Book> UpdateAsync(int id, Book book);
        public Task<Book> DeleteAsync(int id);
        public Task<Book> AddAsync(Book book);
    }
}
