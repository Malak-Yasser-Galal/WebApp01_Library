using Microsoft.EntityFrameworkCore;
using WebApp01_Library.Data;
using WebApp01_Library.Models;

namespace WebApp01_Library.Repository
{
    public class BookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllAsync()
            => await _context.Books.Include(b => b.Author).ToListAsync();

        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }
    }
}
