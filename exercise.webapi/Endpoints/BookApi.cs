using exercise.webapi.DTOs;
using exercise.webapi.Models;
using exercise.webapi.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;

namespace exercise.webapi.Endpoints
{
    public static class BookApi
    {
        public static void ConfigureBooksApi(this WebApplication app)
        {
            var books = app.MapGroup("books");

            books.MapGet("/{id}", GetBook);
            books.MapGet("/", GetAllBooks);
            books.MapPut("/{id}", UpdateBook);
            books.MapDelete("/{id}", DeleteBook);
            books.MapPost("/", CreateBook);
        }




        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        private static async Task<IResult> GetBook(IRepository<Book> repository, int Id)
        {
            var book = await repository.GetById(Id,q =>q.Include( b => b.Author).Include(b => b.Publisher));
            if (book == null) return TypedResults.NotFound();

            BookGet pBook = new BookGet();
            pBook.Title = book.Title;
            PublisherNoBook publisher = new PublisherNoBook();
            publisher.Name = book.Publisher.Name;
            pBook.Publisher = publisher;

            AuthorOnly author = new AuthorOnly();
            author.FirstName = book.Author.FirstName;
            author.LastName = book.Author.LastName;
            author.Email = book.Author.Email;
            pBook.Author = author;

            return TypedResults.Ok(pBook);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        private static async Task<IResult> GetAllBooks(IRepository<Book> repository)
        {
            var books = await repository.GetWithIncludes(b => b.Include(a => a.Author).Include(b => b.Publisher));
            List<BookGet> response = new List<BookGet>();
            foreach ( var book in books)
            {
                BookGet pBook = new BookGet();
                pBook.Title = book.Title;
                PublisherNoBook publisher = new PublisherNoBook();
                publisher.Name = book.Publisher.Name;
                pBook.Publisher = publisher;
                AuthorOnly author = new AuthorOnly();
                author.FirstName = book.Author.FirstName;
                author.LastName = book.Author.LastName;
                author.Email = book.Author.Email;
                pBook.Author = author;
                response.Add(pBook);
            }
            return TypedResults.Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        private static async Task<IResult> UpdateBook(IRepository<Book> bRepository, IRepository<Author> aRepository, int Id, int authorId)
        {
            Book? book = await bRepository.GetById(Id);
            if (book == null) return TypedResults.NotFound("Book not found");
            if (book.AuthorId == authorId) return TypedResults.Conflict("New author is already the original author");

            Author? author = await aRepository.GetById(authorId);
            if (author == null) return TypedResults.NotFound("Author not found");

            book.AuthorId = authorId;
            book.Author = author; // necessary??

            await bRepository.Update(book);

            BookGet pBook = new BookGet();
            pBook.Title = book.Title;
            AuthorOnly nAuthor = new AuthorOnly();
            nAuthor.FirstName = book.Author.FirstName;
            nAuthor.LastName = book.Author.LastName;
            nAuthor.Email = book.Author.Email;
            pBook.Author = nAuthor;

            return TypedResults.Ok(pBook);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        private static async Task<IResult> DeleteBook(IRepository<Book> repository, int id)
        {
            Book? book = await repository.GetById(id);
            if (book == null) return TypedResults.NotFound("Book not found");
            
            return await repository.Delete(book.Id) != null ? TypedResults.Ok() : TypedResults.InternalServerError();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        private static async Task<IResult> CreateBook(IRepository<Book> bRepository, IRepository<Author> aRepository, BookPost bookpost)
        {
            Book book = new Book();
            if (bookpost.Title.Length == 0) return TypedResults.BadRequest();
            book.Title = bookpost.Title;
            Author? author = await aRepository.GetById(bookpost.AuthorId);
            if (author == null) return TypedResults.NotFound("Author not found");
            book.AuthorId = author.Id;
            await bRepository.Insert(book);

            return TypedResults.Created();
        }
    }
}
