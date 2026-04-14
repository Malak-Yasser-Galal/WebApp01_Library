using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp01_Library.DTOs.Author;
using WebApp01_Library.Service;

namespace WebApp01_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly AuthorService _service;

        public AuthorController(AuthorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAll());

        [HttpPost]
        public async Task<IActionResult> Create(CreateAuthor dto)
        {
            await _service.Create(dto);
            return Ok("Author created");
        }
    }
}
