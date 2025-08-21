using exercise.webapi.Models;

namespace exercise.webapi.DTOs
{
    public class BookNoAuthor
    {
        public string Title { get; set; }
        public PublisherNoBook Publisher { get; set; }
    }
}
