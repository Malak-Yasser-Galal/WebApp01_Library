using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;


namespace WebApp01_Library.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options) { }
        public DbSet<Models.Book> Books { get; set; } = null!;
        public DbSet<Models.Author> Authors { get; set; } = null!;
        public DbSet<Models.Borrower> Borrowers { get; set; } = null!;
        public DbSet<Models.Loan> Loans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //one to many to  Author=>book
            modelBuilder.Entity<Models.Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);
            // many to many book=>borrower
            modelBuilder.Entity<Models.Loan>()
                .HasKey(od => new { od.BookId, od.BorrowerId });//composite key

            modelBuilder.Entity<Models.Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);

            modelBuilder.Entity<Models.Loan>()
                .HasOne(l => l.Borrower)
                .WithMany(br => br.Loans)
                .HasForeignKey(l => l.BorrowerId);
        }
    }
}
