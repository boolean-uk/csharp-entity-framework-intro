
using exercise.webapi.DTOs;
using exercise.webapi.Models;
using exercise.webapi.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace exercise.webapi.Endpoints
{
    public static class PublisherApi
    {
        public static void ConfigurePublishersApi(this WebApplication app)
        {
            app.MapGet("/publisher/{id}", GetPublisher);
            app.MapGet("/publisher", GetPublishers);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        private static async Task<IResult> GetPublisher(IRepository<Publisher> repository, int id)
        {
            var publisher = await repository.GetById(id, a => a.Include(b => b.Books).ThenInclude(c => c.Author));
            if (publisher == null) return TypedResults.NotFound();
            var results = new List<PublisherGet>();
        
            PublisherGet pub = new PublisherGet();
            pub.Name = publisher.Name;
            foreach (Book book in publisher.Books)
            {
                BookAuthorNoPublisher bookWithPublisher = new BookAuthorNoPublisher();
                bookWithPublisher.Title = book.Title;
                AuthorOnly author = new AuthorOnly();
                author.FirstName = book.Author.FirstName;
                author.LastName = book.Author.LastName;
                author.Email = book.Author.Email;
                bookWithPublisher.Author = author;
                pub.Books.Add(bookWithPublisher);
            }
            results.Add(pub);
            
            return TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        private static async Task<IResult> GetPublishers(IRepository<Publisher> repository)
        {
            var publishers = await repository.GetWithIncludes(a => a.Include(b => b.Books).ThenInclude(c => c.Author));
            var results = new List<PublisherGet>();
            foreach (Publisher publisher in publishers)
            {
                PublisherGet pub = new PublisherGet();
                pub.Name = publisher.Name;
                foreach( Book book in publisher.Books)
                {
                    BookAuthorNoPublisher bookWithPublisher = new BookAuthorNoPublisher();
                    bookWithPublisher.Title = book.Title;
                    AuthorOnly author = new AuthorOnly();
                    author.FirstName = book.Author.FirstName;
                    author.LastName = book.Author.LastName;
                    author.Email = book.Author.Email;
                    bookWithPublisher.Author = author;
                    pub.Books.Add(bookWithPublisher);
                }
                results.Add(pub);
            }
            return TypedResults.Ok(results);
        }

    }
}
