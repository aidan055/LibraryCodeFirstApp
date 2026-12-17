using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryCodeFirstApp.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        public decimal Price { get; set; }

        [ForeignKey("Author")]
        public int AuthorId { get; set; }

        public virtual Author Author { get; set; }
        public virtual ICollection<Loan> Loans { get; set; }
    }
}