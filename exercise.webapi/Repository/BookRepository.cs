using exercise.webapi.Data;
using exercise.webapi.DTOs;
using exercise.webapi.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading.Tasks;

namespace exercise.webapi.Repository
{
    public class BookRepository: IBookRepository
    {
        DataContext _db;
        
        public BookRepository(DataContext db)
        {
            _db = db;
        }
        private AuthorGet GetAuthorGet(int id)
        {
            AuthorGet showAuthor = new AuthorGet();
            Author? author =  _db.Authors.Find(id);
            if (author != null)
            {
                showAuthor.FirstName = author.FirstName;
                showAuthor.LastName = author.LastName;
                showAuthor.Email = author.Email;
            }
            return showAuthor;
        }

        public async Task<IEnumerable<BookGet>> GetAllBooks()
        {
            List<BookGet> all_books = new List<BookGet>();
            List<Book> books = await _db.Books.Include(b => b.Author).ToListAsync();
            foreach (Book book in books) 
            {
                int authorId = book.AuthorId;
                AuthorGet showAuthor = GetAuthorGet(authorId);

                BookGet showBook = new BookGet();
                showBook.Title = book.Title;
                showBook.Author = showAuthor;
                all_books.Add(showBook);
            }
            return all_books;
        }

        public async Task<BookGet> GetBook(int id)
        {
            BookGet showBook = new BookGet();
            List<Book> books = await _db.Books.Include(b => b.Author).ToListAsync();
            Book? realBook = books.Find(b => b.Id == id);
            if (realBook != null) 
            {
                int authorId = realBook.AuthorId;
                AuthorGet showAuthor = GetAuthorGet(authorId);

                showBook.Title = realBook.Title;
                showBook.Author = showAuthor;
            }
            return showBook;
        }



        public async Task<BookGet> UpdateBook(int bookId, int authorId)
        {
            Author? authorExist = _db.Authors.Find(authorId);
            Book? realBook = _db.Books.Find(bookId);
            if (realBook != null && authorExist != null) 
            {
                realBook.Author = authorExist;
                realBook.AuthorId = authorId;
                await _db.SaveChangesAsync();
            }
            else if (authorExist == null)
            {
                return new BookGet();
            }
            return await GetBook(bookId);
        }
        public async Task<BookGet> DeleteBook(int bookId)
        {
            Book? realBook = _db.Books.Find(bookId);
            if (realBook != null)
            {
                BookGet deletedBook = GetBook(bookId).Result;
                _db.Books.Remove(realBook);
                await _db.SaveChangesAsync();
                return deletedBook;
            }

            return new BookGet();
        }

        public async Task<BookGet> CreateBook(string title, int authorId)
        {
            Author? authorExist = await _db.Authors.FindAsync(authorId);
            Book newBook = new Book();

            if (authorExist != null)
            {
                newBook.Title = title;
                newBook.AuthorId = authorId;
                newBook.Author = authorExist;
                _db.Books.Add(newBook);

            }
            await _db.SaveChangesAsync();
            //return newBook;
            return await GetBook(newBook.Id);
        }
    }
}
