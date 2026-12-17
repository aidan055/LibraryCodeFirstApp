namespace LibraryCodeFirstApp.Migrations
{
    using LibraryCodeFirstApp.Models;
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<LibraryCodeFirstApp.LibraryContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(LibraryCodeFirstApp.LibraryContext context)
        {
            context.Authors.AddOrUpdate(
                a => a.FullName,
                new Author { AuthorId = 1, FullName = "Çingiz Abdullayev" },
                new Author { AuthorId = 2, FullName = "Elxan Elatlı" },
                new Author { AuthorId = 3, FullName = "George Orwell" }
            );
            context.SaveChanges();

            context.Books.AddOrUpdate(
                b => b.Title,
                new Book { Title = "Mavi Mələklər", AuthorId = 1, Price = 12.50m },
                new Book { Title = "Qan Ləkəsi", AuthorId = 1, Price = 14.00m },
                new Book { Title = "Qisas Gecəsi", AuthorId = 2, Price = 11.00m },
                new Book { Title = "Xəyanət", AuthorId = 2, Price = 10.50m },
                new Book { Title = "1984", AuthorId = 3, Price = 15.00m },
                new Book { Title = "Heyvanıstan", AuthorId = 3, Price = 9.50m }
            );

            context.Members.AddOrUpdate(
                m => m.Email,
                new Member { FullName = "Aydan Məmmədli", Email = "aydan@mail.com" },
                new Member { FullName = "Nigar Əliyeva", Email = "nigar@mail.com" }
            );
        }
    }
}