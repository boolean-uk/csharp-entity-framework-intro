using exercise.webapi.DTOs;
using exercise.webapi.Models;
using exercise.webapi.Repository;
using static System.Reflection.Metadata.BlobBuilder;

namespace exercise.webapi.Endpoints
{
    public static class BookApi
    {
        public static void ConfigureBooksApi(this WebApplication app)
        {
            app.MapGet("/books", GetAllBooks);
            app.MapGet("/book{id}", GetBook);
            app.MapPut("/book{id}", UpdateBook);
            app.MapDelete("/book{id}", DeleteBook);
            app.MapPost("/book", CreateBook);
        }

        private static async Task<IResult> GetAllBooks(IBookRepository bookRepository)
        {
            var books = await bookRepository.GetAllBooks();
            return TypedResults.Ok(books);
        }

        private static async Task<IResult> GetBook(IBookRepository bookRepository, int id)
        {
            BookGet book = await bookRepository.GetBook(id);
            if (book.Title != null)
            {
                return TypedResults.Ok(book);
            }
            return TypedResults.NotFound(book);
        }

        private static async Task<IResult> UpdateBook(IBookRepository bookRepository, int bookId, int authorId)
        {
            BookGet book = await bookRepository.UpdateBook(bookId, authorId);
            if (book.Title == null) {
                return TypedResults.NotFound(book);
            }
            return TypedResults.Ok(book);
        }

        private static async Task<IResult> DeleteBook(IBookRepository bookRepository, int bookId)
        {
            BookGet book = await bookRepository.DeleteBook(bookId);
            if (book.Title == null)
            {
                return TypedResults.NotFound(book);
            }
            return TypedResults.Ok(book);
        }

        private static async Task<IResult> CreateBook(IBookRepository bookRepository, string bookTitle, int authorId)
        {
            BookGet book = await bookRepository.CreateBook(bookTitle, authorId);
            if (book.Author == null)
            {
                return TypedResults.NotFound(book);
            }
            return TypedResults.Ok(book);
        }

    }
}
