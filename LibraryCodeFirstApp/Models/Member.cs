using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryCodeFirstApp.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(150)]
        [Index(IsUnique = true)]
        public string Email { get; set; }

        public virtual ICollection<Loan> Loans { get; set; }
    }
}