using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryCodeFirstApp.Models
{
    public class Author
    {
        public int AuthorId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}