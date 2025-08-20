using exercise.webapi.DTOs.Book;
using exercise.webapi.Models;

namespace exercise.webapi.DTOs.Author
{
    public class AuthorGet
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public List<BookNoAuthorDTO> Books { get; set; } = new List<BookNoAuthorDTO>();
    }
}
