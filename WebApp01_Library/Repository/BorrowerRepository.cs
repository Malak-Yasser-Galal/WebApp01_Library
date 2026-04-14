using WebApp01_Library.Data;
using WebApp01_Library.Models;

namespace WebApp01_Library.Repository
{
    public class BorrowerRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowerRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Borrower borrower)
        {
            await _context.Borrowers.AddAsync(borrower);
            await _context.SaveChangesAsync();
        }
    }
}
