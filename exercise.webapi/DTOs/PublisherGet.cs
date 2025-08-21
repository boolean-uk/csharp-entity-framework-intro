namespace exercise.webapi.DTOs
{
    public class PublisherGet
    {
        //public int Id { get; set; }
        public string Name { get; set; }
        public List<BookAuthorNoPublisher> Books { get; set; } = new List<BookAuthorNoPublisher>();
    }
}
