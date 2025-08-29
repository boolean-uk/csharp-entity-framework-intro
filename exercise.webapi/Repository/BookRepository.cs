using exercise.webapi.Data;
using exercise.webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.webapi.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly DataContext _db;

        public BookRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<Book> CreateBook(Book book, List<int> authorIds)
        {
            foreach (var authorId in authorIds)
            {
                book.BookAuthors.Add(new BookAuthor { Book = book, AuthorId = authorId });
            }

            _db.Books.Add(book);
            await _db.SaveChangesAsync();

            return book;
        }

        public async Task<bool> DeleteBook(int bookId)
        {
            var book = await _db.Books.FindAsync(bookId);
            if (book == null) return false;

            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Book>> GetAllBooks()
        {
            return await _db.Books
                .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .ToListAsync();
        }
        public async Task<Book?> UpdateBook(int id, BookDTO dto)
        {
            var book = await _db.Books
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return null;

            // update title
            book.Title = dto.Title;

            // remove old authors
            book.BookAuthors.Clear();

            // add new authors
            foreach (var author in dto.Authors)
            {
                book.BookAuthors.Add(new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = author.Id
                });
            }

            await _db.SaveChangesAsync();
            return book;
        }
    }
}
