using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }

        // Título del libro
        public string Title { get; set; } = string.Empty;

        // Autor del libro
        public string Author { get; set; } = string.Empty;

        // Año de publicación
        public int Year { get; set; }

        // Cantidad disponible en stock
        public int Stock { get; set; }
    }
}

