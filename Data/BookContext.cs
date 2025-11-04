using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment11._1.Models;

namespace Assignment11._1.Data
{
    public class BookContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(GetBooks());
            base.OnModelCreating(modelBuilder);
        }

        private Book[] GetBooks()
        {
            return new Book[]
            {
                 new Book
                 {
                    ID=1,
                    ISBN=234243234,
                    Name="To Sea",
                    Author="Brian Tennison",
                    Description="Fantasy book."
                 },
                 new Book
                 {
                    ID=2,
                    ISBN=234243234,
                    Name="Running Man",
                    Author="Stephen King",
                    Description="SciFi book."
                 },

            };

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

    }
}
