using exercise.webapi.DTOs;
using exercise.webapi.Models;

namespace exercise.webapi.Repository
{
    public interface IBookRepository
    {
        Task<Book> AddBook(BookPost newbook);
        Task<Book> DeleteBook(int id);
        Task<IEnumerable<Book>> GetAllBooks();
        Task<IEnumerable<Author>> GetAllAuthors();
        Task<Author> GetAuthorById(int authorid);
        Task<Book> GetBookById(int id);
        Task<Book> UpdateBook(Book b);
        Task<IEnumerable<Book>> GetAuthorBooks(int id);

        void Populate();
    }
}
