using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryCodeFirstApp.Models
{
    public class Loan
    {
        public int LoanId { get; set; }

        [ForeignKey("Book")]
        public int BookId { get; set; }

        [ForeignKey("Member")]
        public int MemberId { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public virtual Book Book { get; set; }
        public virtual Member Member { get; set; }
    }
}