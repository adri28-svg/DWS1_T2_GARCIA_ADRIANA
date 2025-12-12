namespace Library.Application.DTOs
{
    public class LoanDto
    {
        public int Id { get; set; }              // Identificador del préstamo
        public int BookId { get; set; }          // Relación con el libro
        public DateTime LoanDate { get; set; }   // Fecha del préstamo
        public DateTime? ReturnDate { get; set; } // Fecha de devolución (puede ser null)
        public object BookTitle { get; internal set; }
    }
}
