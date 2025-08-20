namespace exercise.webapi.DTOs
{
    public class BookPost
    {
        public BookPost(string title, int authorId)
        {
            Title = title;
            AuthorId = authorId;
        }
        public string Title { get; set; }
        public int AuthorId { get; set; }

    }
}
