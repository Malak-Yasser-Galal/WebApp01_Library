using WebApp01_Library.DTOs.Author;
using WebApp01_Library.Models;
using WebApp01_Library.Repository;

namespace WebApp01_Library.Service
{
    public class AuthorService
    {
        private readonly AuthorRepository _repo;

        public AuthorService(AuthorRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<AuthorDTO>> GetAll()
        {
            var authors = await _repo.GetAllAsync();

            return authors.Select(a => new AuthorDTO
            {
                Id = a.Id,
                Name = a.Name
            }).ToList();
        }

        public async Task Create(CreateAuthor dto)
        {
            await _repo.AddAsync(new Author
            {
                Name = dto.Name,
                BirthDate = dto.BirthDate
            });
        }
    }
}
