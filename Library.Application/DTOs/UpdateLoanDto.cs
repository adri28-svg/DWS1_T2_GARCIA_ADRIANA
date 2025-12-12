using System;
using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs
{
    public class UpdateLoanDto
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}
