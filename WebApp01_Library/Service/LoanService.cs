using WebApp01_Library.Data;
using WebApp01_Library.DTOs.Loan;
using WebApp01_Library.Models;

namespace WebApp01_Library.Service
{
    public class LoanService
    {
        private readonly LibraryDbContext _context;

        public LoanService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task Create(CreateLoan dto)
        {
            var loan = new Loan
            {
                BookId = dto.BookId,
                BorrowerId = dto.BorrowerId,
                LoanDate = dto.LoanDate,
                ReturnDate = dto.ReturnDate
            };

            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }
    }
}
