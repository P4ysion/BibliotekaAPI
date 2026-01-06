using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Models;

namespace BibliotekaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Copy> Copies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Book>()
                .HasOne(b => b.author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.authorId);

            modelBuilder.Entity<Copy>()
                .HasOne(c => c.book)
                .WithMany(b => b.Copies)
                .HasForeignKey(c => c.bookId);
        }
    }
}