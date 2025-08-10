using Microsoft.EntityFrameworkCore;
using BookApi.Models;

namespace BookApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }


        //Dummy data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    ISBN = "9780131101630",
                    Title = "The C Programming Language",
                    Author = "Kernighan & Ritchie",
                    PublicationYear = 1988
                },
                new Book
                {
                    ISBN = "9780262033848",
                    Title = "Introduction to Algorithms",
                    Author = "CLRS",
                    PublicationYear = 2009
                });
        }
    }
}
