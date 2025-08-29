using exercise.webapi.Models;
using exercise.webapi.Repository;

namespace exercise.webapi.Endpoints
{
    public static class BookApi
    {
        public static void ConfigureBooksApi(this WebApplication app)
        {
            app.MapGet("/books", GetBooks);
            app.MapPost("/books", CreateBook);
            app.MapPut("/books/{id}", UpdateBook);
            app.MapDelete("/books/{id}", DeleteBook);
        }

        // GET /books
        private static async Task<IResult> GetBooks(IBookRepository repo)
        {
            var books = await repo.GetAllBooks();

            var bookDTOs = books.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Authors = b.BookAuthors
                    .Select(ba => new AuthorDTO
                    {
                        Id = ba.Author.Id,
                        FullName = $"{ba.Author.FirstName} {ba.Author.LastName}"
                    })
                    .ToList()
            });

            return TypedResults.Ok(bookDTOs);
        }

        // POST /books
        private static async Task<IResult> CreateBook(BookDTO bookDto, IBookRepository repo)
        {
            var book = new Book
            {
                Title = bookDto.Title,
                BookAuthors = new List<BookAuthor>()
            };

            var created = await repo.CreateBook(book, bookDto.Authors.Select(a => a.Id).ToList());

            // return as DTO (not raw EF entity)
            var resultDto = new BookDTO
            {
                Id = created.Id,
                Title = created.Title,
                Authors = created.BookAuthors
                    .Select(ba => new AuthorDTO
                    {
                        Id = ba.Author.Id,
                        FullName = $"{ba.Author.FirstName} {ba.Author.LastName}"
                    })
                    .ToList()
            };

            return TypedResults.Created($"/books/{created.Id}", resultDto);
        }

        // PUT /books/{id}
        private static async Task<IResult> UpdateBook(int id, BookDTO bookDto, IBookRepository repo)
        {
            var updated = await repo.UpdateBook(id, bookDto);
            if (updated == null)
                return TypedResults.NotFound();

            var resultDto = new BookDTO
            {
                Id = updated.Id,
                Title = updated.Title,
                Authors = updated.BookAuthors
                    .Select(ba => new AuthorDTO
                    {
                        Id = ba.Author.Id,
                        FullName = $"{ba.Author.FirstName} {ba.Author.LastName}"
                    })
                    .ToList()
            };

            return TypedResults.Ok(resultDto);
        }

        // DELETE /books/{id}
        private static async Task<IResult> DeleteBook(int id, IBookRepository repo)
        {
            var deleted = await repo.DeleteBook(id);
            return deleted ? TypedResults.Ok() : TypedResults.NotFound();
        }
    }
}
