using exercise.webapi.Models;

namespace exercise.webapi.DTOs
{
    public class BookDTO
    {
        public BookDTO(string title, AuthorDTO? author)
        {
            Title = title;
            Author = author;
        }
        public string Title { get; set; }
        public AuthorDTO? Author { get; set; }
    }
}
