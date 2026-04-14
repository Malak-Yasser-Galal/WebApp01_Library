namespace WebApp01_Library.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ISBN { get; set; }
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();

    }
}
