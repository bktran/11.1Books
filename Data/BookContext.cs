using _11._1Books.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._1Books.Data
{
    public class BookContext:DbContext
    {
        public DbSet<Book> Books { get; set; }
        public BookContext(DbContextOptions<BookContext> options) : base(options) 
        {
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(GetBooks());
        }

        private Book[] GetBooks()
        {
            return new Book[]
            {
                new Book
                {
                    ISBN = 1000,
                    Title = "1984",
                    Author = "George Orwell",
                    Genre = "Novel"
                }
            };
        }
    }
}
