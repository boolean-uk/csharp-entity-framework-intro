using exercise.webapi.DTOs;
using exercise.webapi.Repository;

namespace exercise.webapi.Endpoints
{
    public static class AuthorApi
    {
        public static void ConfigureAuthorsApi(this WebApplication app)
        {
            app.MapGet("/authors", GetAllAuthors);
            app.MapGet("/author{id}", GetAuthor);
            ;
        }

        private static async Task<IResult> GetAllAuthors(IAuthorRepository authorRepository)
        {
            var books = await authorRepository.GetAllAuthors();
            return TypedResults.Ok(books);
        }
        private static async Task<IResult> GetAuthor(IAuthorRepository authorRepository, int id)
        {
            AuthorWithBooksGet author = await authorRepository.GetAuthor(id);
            if (author.FirstName == null) { 
                return TypedResults.NotFound(author);
            }
            return TypedResults.Ok(author);
        }
    }
}
