using AutoMapper;
using Library.Application.DTOs;
using Library.Application.Ports.In;
using Library.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_GARCIA_ADRIANA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;
        private readonly IMapper _mapper;

        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        // ✅ GET: api/loans
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var loans = await _loanService.GetAllAsync();
            return Ok(loans);
        }

        // ✅ GET: api/loans/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _loanService.GetByIdAsync(id);
            if (loan == null)
                return NotFound();

            return Ok(loan);
        }

        // ✅ POST: api/loans
        [HttpPost]
        public async Task<IActionResult> Create(CreateLoanDto dto)
        {
            var loan = _mapper.Map<Loan>(dto);

            await _loanService.AddAsync(loan);

            return Ok(loan);
        }
        // ✅ PUT: api/loans/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateLoanDto dto)
        {
            var loan = _mapper.Map<Loan>(dto);
            loan.Id = id;

            await _loanService.UpdateAsync(loan);

            return NoContent();
        }


        // ✅ DELETE: api/loans/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _loanService.DeleteAsync(id);
            return NoContent();
        }

    }
}
