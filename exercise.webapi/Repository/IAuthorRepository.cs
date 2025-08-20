using exercise.webapi.DTOs;

namespace exercise.webapi.Repository
{
    public interface IAuthorRepository
    {
        public Task<IEnumerable<AuthorGet>> GetAllAuthors();

        public Task<AuthorGet> GetAuthor(int id);
    }    
}
