using exercise.webapi.DTOs;
using exercise.webapi.Models;
using exercise.webapi.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;

namespace exercise.webapi.Endpoints
{
    public static class AuthorApi
    {
        public static void ConfigureAuthorsApi(this WebApplication app)
        {
            app.MapGet("/author/{id}", GetAuthor);
            app.MapGet("/author", GetAllAuthors);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        private static async Task<IResult> GetAuthor(IRepository<Author> repository, int id)
        {
            var author = await repository.GetById(id, q=>q.Include( a => a.Books).ThenInclude(b => b.Publisher));
            if (author == null) return TypedResults.NotFound("Author not found.");

            List<BookNoAuthor> books = new List<BookNoAuthor>();
            AuthorGet pAuthor = new AuthorGet();
            pAuthor.FirstName = author.FirstName;
            pAuthor.LastName = author.LastName;
            pAuthor.Email = author.Email;
            foreach (var book in author.Books)
            {
                PublisherNoBook publisher = new PublisherNoBook();
                publisher.Name = book.Publisher.Name;
                books.Add(new BookNoAuthor { Title = book.Title, Publisher = publisher });
            }
            pAuthor.Books = books;


            return TypedResults.Ok(pAuthor);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]

        private static async Task<IResult> GetAllAuthors(IRepository<Author> repository)
        {
            var authors = await repository.GetWithIncludes(q => q.Include(a => a.Books).ThenInclude(b => b.Publisher));

            List<AuthorGet> authorsGet = new List<AuthorGet>();
            foreach (var author in authors)
            {
                List<BookNoAuthor> books = new List<BookNoAuthor>();
                AuthorGet pAuthor = new AuthorGet();
                pAuthor.FirstName = author.FirstName;
                pAuthor.LastName = author.LastName;
                pAuthor.Email = author.Email;
                foreach (var book in author.Books)
                {
                    PublisherNoBook publisher = new PublisherNoBook();
                    publisher.Name = book.Publisher.Name;
                    books.Add(new BookNoAuthor { Title = book.Title, Publisher = publisher });
                }
                pAuthor.Books = books;
                authorsGet.Add(pAuthor);
            }

            return TypedResults.Ok(authorsGet);
        }
    }
}
