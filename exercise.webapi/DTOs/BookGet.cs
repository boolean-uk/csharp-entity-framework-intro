using exercise.webapi.Models;

namespace exercise.webapi.DTOs
{
    public class BookGet
    {
        public string Title { get; set; }
        public PublisherNoBook Publisher { get; set; }
        public AuthorOnly Author { get; set; }
    }
}
