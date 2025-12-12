using AutoMapper;
using Library.Application.DTOs;
using Library.Application.Ports.In;
using Library.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_GARCIA_ADRIANA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;


        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // ✅ GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        // ✅ GET: api/books/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // ✅ POST: api/books
        [HttpPost]
        public async Task<IActionResult> Create(CreateBookDto dto)
        {
            var book = _mapper.Map<Book>(dto);
            var created = await _bookService.CreateAsync(book);
            return Ok(created);
        }


        // ✅ PUT: api/books/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateBookDto dto)
        {
            var book = _mapper.Map<Book>(dto);
            book.Id = id; // asignamos el id que viene por URL

            await _bookService.UpdateAsync(book);

            return NoContent();
        }


        // ✅ DELETE: api/books/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookService.DeleteAsync(id);
            return NoContent();
        }

    }
}




