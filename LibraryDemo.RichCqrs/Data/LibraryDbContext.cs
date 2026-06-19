using LibraryDemo.RichCqrs.Domain;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.RichCqrs.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Patron> Patrons => Set<Patron>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patron>(patron =>
        {
            patron.HasKey(p => p.Id);
            patron.Property(p => p.Name);
            patron.Property(p => p.Email);

            // Map private backing field _loans
            patron.HasMany(p => p.Loans)
                  .WithOne()
                  .HasForeignKey(l => l.PatronId);

            patron.Navigation(p => p.Loans)
                  .HasField("_loans")
                  .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Loan>(loan =>
        {
            loan.HasKey(l => l.Id);
            loan.Property(l => l.BookTitle);
            loan.Property(l => l.BorrowedDate);
            loan.Property(l => l.DueDate);
            loan.Property(l => l.ReturnedDate);
            loan.Property(l => l.RenewalCount);
        });
    }
}
