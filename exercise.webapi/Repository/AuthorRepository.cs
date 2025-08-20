using exercise.webapi.Data;
using exercise.webapi.DTOs;
using exercise.webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.webapi.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        DataContext _db;

        public AuthorRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<AuthorWithBooksGet>> GetAllAuthors()
        {
            List<AuthorWithBooksGet> all_authors = new List<AuthorWithBooksGet>();
            List<Author> authors = await _db.Authors.Include(b => b.Books).ToListAsync();
            //List<Book> books = await _db.Books.Include(b => b.Author).ToListAsync()
            foreach (Author a in authors)
            {
                AuthorWithBooksGet showAuthor = await GetAuthor(a.Id);
                all_authors.Add(showAuthor);
            }
            return all_authors;
        }

        
        public async Task<AuthorWithBooksGet> GetAuthor(int id)
        {
            AuthorWithBooksGet showAuthor = new AuthorWithBooksGet();
            List<Author> authors = await _db.Authors.Include(b => b.Books).ToListAsync();
            Author? author = authors.FirstOrDefault(a => a.Id == id);
            if (author != null)
            {
                showAuthor.FirstName = author.FirstName;
                showAuthor.LastName = author.LastName;
                showAuthor.Email = author.Email;
                showAuthor.Books = GetAllBooks(author);
            }
            return showAuthor;
        }
        
        private ICollection<BookTitleGet> GetAllBooks(Author author)
        {
            List<BookTitleGet> all_books = new List<BookTitleGet>();
            foreach (Book b in author.Books)
            {
                BookTitleGet showBook = new BookTitleGet();
                showBook.Title = b.Title;
                all_books.Add(showBook);
            }
            return all_books;
        }
    }
}
