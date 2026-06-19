using LibraryDemo.Anemic.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Patron> Patrons => Set<Patron>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Patron)
            .WithMany(p => p.Loans)
            .HasForeignKey(l => l.PatronId);
    }
}
