using exercise.webapi.Models;

namespace exercise.webapi.DTOs
{
    public class AuthorNoBook
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public PublisherNoBook Publisher { get; set; }
    }
}
