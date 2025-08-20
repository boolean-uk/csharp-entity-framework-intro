using exercise.webapi.DTOs;

namespace exercise.webapi.Repository
{
    public interface IAuthorRepository
    {
        public Task<IEnumerable<AuthorWithBooksGet>> GetAllAuthors();

        public Task<AuthorWithBooksGet> GetAuthor(int id);
    }    
}
