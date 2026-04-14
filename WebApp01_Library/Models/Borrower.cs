namespace WebApp01_Library.Models
{
    public class Borrower
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime MembershipDate { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();
    }
}
