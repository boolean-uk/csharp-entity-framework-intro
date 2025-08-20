using exercise.webapi.Models;

namespace exercise.webapi.Repository
{
    public interface IAuthorRepository
    {
        public Task<IEnumerable<Author>> GetAllAsync();
        public Task<Author> GetByIdAsync(int id);
    }
}
