using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp01_Library.DTOs.Borrower;
using WebApp01_Library.Service;

namespace WebApp01_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowerController : ControllerBase
    {
        private readonly BorrowerService _service;

        public BorrowerController(BorrowerService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBorrower dto)
        {
            await _service.Create(dto);
            return Ok("Borrower created");
        }
    }
}
