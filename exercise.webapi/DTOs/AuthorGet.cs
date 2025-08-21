using exercise.webapi.Models;

namespace exercise.webapi.DTOs
{
    public class AuthorGet
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public ICollection<BookNoAuthor> Books { get; set; } = new List<BookNoAuthor>();
    }
}
