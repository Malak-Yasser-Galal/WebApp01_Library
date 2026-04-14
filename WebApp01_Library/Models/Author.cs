namespace WebApp01_Library.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate{ get; set; }

        public List<Book> Books { get; set; } = new List<Book>();

    }
}
