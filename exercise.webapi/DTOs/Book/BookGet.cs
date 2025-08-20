using exercise.webapi.DTOs.Author;
using exercise.webapi.Models;

namespace exercise.webapi.DTOs.Book
{
    public class BookGet
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public AuthorNoBooksDTO Author { get; set; }
    }
}
