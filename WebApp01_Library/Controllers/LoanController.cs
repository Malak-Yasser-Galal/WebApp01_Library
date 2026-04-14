using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp01_Library.DTOs.Loan;
using WebApp01_Library.Service;

namespace WebApp01_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly LoanService _service;

        public LoanController(LoanService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLoan dto)
        {
            await _service.Create(dto);
            return Ok("Loan created");
        }
    }
}
