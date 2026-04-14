namespace WebApp01_Library.DTOs.Book
{
    public class BookDTO
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string AuthorName { get; set; }
    }
}
