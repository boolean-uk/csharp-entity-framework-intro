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
            app.MapGet("/books", GetBooks);
            app.MapGet("/book/{id}", GetBook);
            app.MapPut("/book/{bookid}/{authorid}", UpdateBookAuthor);
            app.MapDelete("/book/{bookid}", DeleteBook);
            app.MapPost("/book", CreateBook);
            app.MapGet("/Author/{id}", GetAuthorBooks);
            app.MapGet("/Author", GetAllAuthors);
            //app.MapPost("/pop", Populate);
        }

        private static async Task<IResult> UpdateBookAuthor(IBookRepository bookRepository, int bookid, int authorid)
        {
            var b = await bookRepository.GetBookById(bookid);
            var a = await bookRepository.GetAuthorById(authorid);
            b.Author = a;
            var ubook = await bookRepository.UpdateBook(b);
            BookDTO dto = new(ubook.Title, new AuthorDTO(ubook.Author.FirstName, ubook.Author.LastName, ubook.Author.Email));
            return TypedResults.Ok(dto);
        }

        private static async Task<IResult> GetBooks(IBookRepository bookRepository)
        {
            var books = await bookRepository.GetAllBooks();
            List<BookDTO> booksDTO = new();

            foreach(Book b in books) 
            {
                BookDTO dto = new(b.Title, new AuthorDTO(b.Author.FirstName, b.Author.LastName, b.Author.Email));
                booksDTO.Add(dto);
            }

            return TypedResults.Ok(booksDTO);
        }

        private static async Task<IResult> GetBook(IBookRepository bookRepository, int id)
        {
            var b = await bookRepository.GetBookById(id);
            AuthorDTO aut = null;

            if (b.Author is not null)
            {
                aut = new AuthorDTO(b.Author.FirstName, b.Author.LastName, b.Author.Email);
            }
            
            BookDTO dto = new(b.Title, aut);

            return TypedResults.Ok(dto);
        }

        private static async Task<IResult> DeleteBook(IBookRepository bookRepository, int id)
        {
            var b = await bookRepository.DeleteBook(id);
            AuthorDTO aut = null;

            if (b.Author is not null)
            {
                aut = new AuthorDTO(b.Author.FirstName, b.Author.LastName, b.Author.Email);
            }

            BookDTO dto = new(b.Title, aut);

            return TypedResults.Ok(dto);
        }

        private static async Task<IResult> CreateBook(IBookRepository bookRepository, BookPost newbook)
        {

            var b = await bookRepository.AddBook(newbook);
            AuthorDTO aut = null;

            if (b.Author is not null)
            {
                aut = new AuthorDTO(b.Author.FirstName, b.Author.LastName, b.Author.Email);
            }
            else
            {
                return TypedResults.NotFound("No author with the provided id was found");
            }

                BookDTO dto = new(b.Title, aut);

            return TypedResults.Ok(dto);
        }
        private static async Task<IResult> GetAuthorBooks(IBookRepository bookRepository, int id)
        {
            var books = await bookRepository.GetAuthorBooks(id);
            List<BookDTO> results = new();

            foreach (Book b in books)
            {
                BookDTO dto = new(b.Title, new AuthorDTO(b.Author.FirstName, b.Author.LastName, b.Author.Email));
                results.Add(dto);
            }

            return TypedResults.Ok(results);
        }

        private static async Task<IResult> GetAllAuthors(IBookRepository bookRepository)
        {
            var authors = await bookRepository.GetAllAuthors();
            List<AuthorDTO> results = new();

            foreach (Author a in authors)
            {
                AuthorDTO dto = new(a.FirstName, a.LastName, a.Email);
                results.Add(dto);
            }

            return TypedResults.Ok(results);
        }

        public static void Populate(IBookRepository bookRepository)
        {
            bookRepository.Populate();
    
        }
    }
}
