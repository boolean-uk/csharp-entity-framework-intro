using exercise.webapi.Data;
using exercise.webapi.DTOs;
using exercise.webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.webapi.Repository
{
    public class BookRepository: IBookRepository
    {
        DataContext _db;
        
        public BookRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<Book> AddBook(BookPost newbook)
        {
            Author? aut = await _db.Authors.FindAsync(newbook.AuthorId);
            Book b = new();
            b.Author = aut;
            b.Title = newbook.Title;
            if(aut is null)
            {
                return b;
            }
            await _db.Books.AddAsync(b);
            await _db.SaveChangesAsync();
            return b;
        }

        public async Task<Book> DeleteBook(int id)
        {
            var book = await _db.Books.FindAsync(id);
            var author = await _db.Authors.FindAsync(book.AuthorId);
            _db.Remove(book);
            await _db.SaveChangesAsync();
            book.Author = author;
            return book;
        }

        public async Task<IEnumerable<Book>> GetAllBooks()
        {
            return await _db.Books.Include(b => b.Author).ToListAsync();

        }

        public async Task<Author> GetAuthorById(int authorid)
        {
            var author = await _db.Authors.FindAsync(authorid);
            return author;
        }

        public async Task<IEnumerable<Author>> GetAllAuthors()
        {
            return await _db.Authors.ToListAsync();

        }

        public async Task<Book> GetBookById(int id)
        {
            var book = await _db.Books.FindAsync(id);
            var author = await _db.Authors.FindAsync(book.AuthorId);
            book.Author = author;
            return book;
        }

        public async Task<Book> UpdateBook(Book b)
        {
            var newb =  _db.Books.Update(b);
            await _db.SaveChangesAsync();
            return newb.Entity;
        }

        public async Task<IEnumerable<Book>> GetAuthorBooks(int id)
        {

            List<Book> books = await _db.Books.Include(b => b.Author).Where(b => b.AuthorId == id).ToListAsync();
            return books;
        }

        public async void Populate()
        {
            
            Seeder seeder = new Seeder();
            foreach(Author a in seeder.Authors)
            {
                _db.Authors.AddAsync(a);
            }
            foreach(Book b in seeder.Books)
            {
                _db.Books.AddAsync(b);
            }
            _db.SaveChangesAsync();
        }
    }
}
