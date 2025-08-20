using exercise.webapi.DTOs;
using exercise.webapi.DTOs.Author;
using exercise.webapi.DTOs.Book;
using exercise.webapi.Models;
using exercise.webapi.Repository;
using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;

namespace exercise.webapi.Endpoints
{
    public static class AuthorApi
    {
        public static void ConfigureAuthorsApi(this WebApplication app)
        {
            var authors = app.MapGroup("authors");

            authors.MapGet("/", GetAuthors);
            authors.MapGet("/{id}", GetAuthorById);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        private static async Task<IResult> GetAuthors(IAuthorRepository authorRepository)
        {
            var authors = await authorRepository.GetAllAsync();

            var response = authors.Select(author => new AuthorGet
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName,
                Email = author.Email,
                Books = author.Books.Select(book => new BookNoAuthorDTO
                {
                    Id = book.Id,
                    Title = book.Title
                }).ToList(),
            }).ToList();

            return TypedResults.Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetAuthorById(IAuthorRepository authorRepository, int id)
        {
            var author = await authorRepository.GetByIdAsync(id);
            if (author == null) return TypedResults.NotFound(new { message = "Author not found." });

            var response = new AuthorGet
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName,
                Email = author.Email,
                Books = author.Books.Select(book => new BookNoAuthorDTO
                {
                    Id = book.Id,
                    Title = book.Title
                }).ToList(),
            };

            return TypedResults.Ok(response);
        }
    }
}
