using Microsoft.AspNetCore.Mvc;
using WebApp01_Library.DTOs;
using WebApp01_Library.DTOs.Book;
using WebApp01_Library.Result;
using WebApp01_Library.Service;


namespace WebApp01_Library.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly BookService _service;

        public BookController(BookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _service.GetAll();

            return Ok(new Result<List<BookDTO>>
            {
                Success = true,
                Message = "Books retrieved successfully",
                Data = books
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBook dto)
        {
            await _service.Create(dto);

            return Ok(new Result<string>
            {
                Success = true,
                Message = "Book created",
                Data = "Done"
            });
        }
    }
}