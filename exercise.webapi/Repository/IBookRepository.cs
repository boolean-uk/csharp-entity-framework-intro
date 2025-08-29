using exercise.webapi.Models;

namespace exercise.webapi.Repository
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllBooks();
        Task<Book> CreateBook(Book book, List<int> authorIds);
        Task<Book?> UpdateBook(int id, BookDTO dto);
        Task<bool> DeleteBook(int bookId);
    }
}
