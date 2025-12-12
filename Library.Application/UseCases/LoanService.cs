using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Ports.In;
using Library.Domain.Entities;
using Library.Domain.Ports.Out;

namespace Library.Application.UseCases
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;

        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<List<Loan>> GetAllAsync()
        {
            return await _loanRepository.GetAllAsync();
        }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            return await _loanRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Loan loan)
        {
            await _loanRepository.AddAsync(loan);
        }

        public async Task UpdateAsync(Loan loan)
        {
            await _loanRepository.UpdateAsync(loan);
        }

        public async Task DeleteAsync(int id)
        {
            await _loanRepository.DeleteAsync(id);
        }
    }
}

