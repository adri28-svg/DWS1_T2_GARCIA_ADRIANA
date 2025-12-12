using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs
{
    public class UpdateBookDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }
    }
}
