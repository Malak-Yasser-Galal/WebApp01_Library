using WebApp01_Library.DTOs.Borrower;
using WebApp01_Library.Models;
using WebApp01_Library.Repository;

namespace WebApp01_Library.Service
{
    public class BorrowerService
    {
        private readonly BorrowerRepository _repo;

        public BorrowerService(BorrowerRepository repo)
        {
            _repo = repo;
        }

        public async Task Create(CreateBorrower dto)
        {
            await _repo.AddAsync(new Borrower
            {
                Name = dto.Name,
                MembershipDate = dto.MembershipDate
            });
        }
    }
}
