using exercise.webapi.DTOs.Author;
using exercise.webapi.DTOs.Book;
using exercise.webapi.Models;
using exercise.webapi.Repository;
using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;

namespace exercise.webapi.Endpoints
{
    public static class BookApi
    {
        public static void ConfigureBooksApi(this WebApplication app)
        {
            var books = app.MapGroup("books");

            books.MapGet("/", GetBooks);
            books.MapGet("/{id}", GetBookById);
            books.MapPut("/{id}", UpdateBook);
            books.MapDelete("/{id}", DeleteBook);
            books.MapPost("/", AddBook);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        private static async Task<IResult> GetBooks(IBookRepository bookRepository)
        {
            var books = await bookRepository.GetAllAsync();

            var response = books.Select(book => new BookGet
            {
                Id = book.Id,
                Title = book.Title,
                Author = new AuthorNoBooksDTO
                { 
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName,
                    Email = book.Author.Email
                }
            }).ToList();

            return TypedResults.Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetBookById(IBookRepository bookRepository, int id)
        {
            var book = await bookRepository.GetByIdAsync(id);
            if (book == null) return TypedResults.NotFound(new { message = "Book not found." });

            var response = new BookGet
            {
                Id = book.Id,
                Title = book.Title,
                Author = new AuthorNoBooksDTO
                {
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName,
                    Email = book.Author.Email
                }
            };

            return TypedResults.Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> UpdateBook(IBookRepository bookRepository, int id, BookPut model)
        {
            var entity = await bookRepository.GetByIdAsync(id);
            if (entity == null) return TypedResults.NotFound(new { message = "Product not found." });

            if (model.Title != null) entity.Title = model.Title;
            if (model.AuthorId != null) entity.AuthorId = model.AuthorId.Value;

            await bookRepository.UpdateAsync(id, entity);

            var newEntity = await bookRepository.GetByIdAsync(id);

            var response = new BookGet
            {
                Id = newEntity.Id,
                Title = newEntity.Title,
                Author = new AuthorNoBooksDTO
                {
                    Id = newEntity.Author.Id,
                    FirstName = newEntity.Author.FirstName,
                    LastName = newEntity.Author.LastName,
                    Email = newEntity.Author.Email
                }
            };

            return TypedResults.Created($"https://localhost:7239/books/{entity.Id}", response);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> DeleteBook(IBookRepository bookRepository, int id)
        {
            var book = await bookRepository.GetByIdAsync(id);
            if (book == null) return TypedResults.NotFound(new { message = "Not found." });

            await bookRepository.DeleteAsync(id);

            var response = new BookGet
            {
                Id = book.Id,
                Title = book.Title,
                Author = new AuthorNoBooksDTO
                {
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName,
                    Email = book.Author.Email
                }
            };

            return TypedResults.Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> AddBook(IBookRepository bookRepository, IAuthorRepository authorRepository, BookPost model)
        {
            var author = await authorRepository.GetByIdAsync(model.AuthorId);
            if (author == null) return TypedResults.NotFound(new { message = "No author found by the provided id." });

            Book entity = new Book();
            entity.Title = model.Title;
            entity.AuthorId = model.AuthorId;
            
            await bookRepository.AddAsync(entity);

            var response = new BookGet
            {
                Id = entity.Id,
                Title = entity.Title,
                Author = new AuthorNoBooksDTO
                {
                    Id = entity.Author.Id,
                    FirstName = entity.Author.FirstName,
                    LastName = entity.Author.LastName,
                    Email = entity.Author.Email
                }
            };

            return TypedResults.Created($"https://localhost:7239/books/{entity.Id}", response);
        }
    }
}
