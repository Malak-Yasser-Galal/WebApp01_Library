using WebApp01_Library.DTOs.Book;
using WebApp01_Library.Models;
using WebApp01_Library.Repository;

namespace WebApp01_Library.Service
{
    public class BookService
    {
        private readonly BookRepository _repo;

        public BookService(BookRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<BookDTO>> GetAll()
        {
            var books = await _repo.GetAllAsync();

            return books.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                AuthorName = b.Author.Name
            }).ToList();
        }

        public async Task Create(CreateBook dto)
        {
            await _repo.AddAsync(new Book
            {
                Title = dto.Title,
                ISBN = dto.ISBN,
                AuthorId = dto.AuthorId
            });
        }
    }
}
