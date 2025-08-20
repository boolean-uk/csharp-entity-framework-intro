namespace exercise.webapi.DTOs
{
    public class AuthorWithBooksGet
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public ICollection<BookTitleGet> Books { get; set; }
    }
}

