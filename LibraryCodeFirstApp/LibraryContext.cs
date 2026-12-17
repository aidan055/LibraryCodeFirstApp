using LibraryCodeFirstApp.Models;
using System.Data.Entity;

namespace LibraryCodeFirstApp
{
    public class LibraryContext : DbContext
    {
        public LibraryContext() : base("name=LibraryCodeFirstConn")
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}