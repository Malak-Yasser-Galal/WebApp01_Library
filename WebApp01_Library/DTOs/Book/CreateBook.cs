namespace WebApp01_Library.DTOs.Book
{
    public class CreateBook
    {
        public required string Title { get; set; }
        public int ISBN { get; set; }
        public int AuthorId { get; set; }
    }
}
