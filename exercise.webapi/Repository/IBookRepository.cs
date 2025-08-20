using exercise.webapi.DTOs;
using exercise.webapi.Models;

namespace exercise.webapi.Repository
{
    public interface IBookRepository
    {
        public Task<IEnumerable<BookGet>> GetAllBooks();

        public Task<BookGet> GetBook(int id);

        public Task<BookGet> UpdateBook(int bookId, int authorId);

        public Task<BookGet> DeleteBook(int id);

        public Task<BookGet> CreateBook(string title, int authorId);


    }


}
