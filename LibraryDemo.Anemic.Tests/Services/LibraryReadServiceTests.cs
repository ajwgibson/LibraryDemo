using LibraryDemo.Anemic.Data;
using LibraryDemo.Anemic.Models;
using LibraryDemo.Anemic.Repositories;
using LibraryDemo.Anemic.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Tests;

public class LibraryReadServiceTests
{
    private static LibraryDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        return new LibraryDbContext(options);
    }

    private static async Task<(LibraryDbContext db, int patron1Id, int patron2Id)> SeedAsync(string dbName)
    {
        var db = CreateDbContext(dbName);

        var patron1 = new Patron { Name = "Alice", Email = "alice@example.com" };
        var patron2 = new Patron { Name = "Bob", Email = "bob@example.com" };

        db.Patrons.AddRange(patron1, patron2);
        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;

        db.Loans.AddRange(
            new Loan
            {
                PatronId = patron1.Id,
                BookTitle = "Clean Architecture",
                BorrowedDate = now.AddDays(-12),
                DueDate = now.AddDays(-10),
                RenewalCount = 0
            },
            new Loan
            {
                PatronId = patron1.Id,
                BookTitle = "Domain-Driven Design",
                BorrowedDate = now.AddDays(-9),
                DueDate = now.AddDays(-6),
                RenewalCount = LoanPolicies.MaxRenewals
            },
            new Loan
            {
                PatronId = patron2.Id,
                BookTitle = "Refactoring",
                BorrowedDate = now.AddDays(-8),
                DueDate = now.AddDays(-2),
                RenewalCount = 0
            },
            new Loan
            {
                PatronId = patron2.Id,
                BookTitle = "Design Patterns",
                BorrowedDate = now.AddDays(-3),
                DueDate = now.AddDays(11),
                RenewalCount = 0
            },
            new Loan
            {
                PatronId = patron2.Id,
                BookTitle = "The Pragmatic Programmer",
                BorrowedDate = now.AddDays(-6),
                DueDate = now.AddDays(-4),
                ReturnedDate = now.AddDays(-1),
                RenewalCount = 0
            });

        await db.SaveChangesAsync();

        return (db, patron1.Id, patron2.Id);
    }

    [Fact]
    public async Task GetDashboardAsync_ReturnsExpectedCounts()
    {
        var (db, _, _) = await SeedAsync(nameof(GetDashboardAsync_ReturnsExpectedCounts));
        var service = CreateService(db);

        var dashboard = await service.GetDashboardAsync();

        Assert.Equal(2, dashboard.PatronCount);
        Assert.Equal(4, dashboard.ActiveLoanCount);
        Assert.Equal(3, dashboard.OverdueLoanCount);
    }

    [Fact]
    public async Task GetActiveLoansAsync_ProjectsCanExtendUsingServicePolicy()
    {
        var (db, _, _) = await SeedAsync(nameof(GetActiveLoansAsync_ProjectsCanExtendUsingServicePolicy));
        var service = CreateService(db);

        var loans = await service.GetActiveLoansAsync();

        var blockedLoan = Assert.Single(loans.Items, l => l.BookTitle == "Domain-Driven Design");
        Assert.False(blockedLoan.CanExtend);
        Assert.Equal(
            LoanPolicies.EvaluateExtension(isActive: true, blockedLoan.RenewalCount).Reason,
            blockedLoan.CannotExtendReason);

        Assert.All(
            loans.Items.Where(l => l.BookTitle != "Domain-Driven Design"),
            l => Assert.True(l.CanExtend));
    }

    [Fact]
    public async Task GetOverdueLoansAsync_AppliesPatronAndBookFilters()
    {
        var (db, patron1Id, _) = await SeedAsync(nameof(GetOverdueLoansAsync_AppliesPatronAndBookFilters));
        var service = CreateService(db);

        var result = await service.GetOverdueLoansAsync(
            pageNumber: 1,
            pageSize: 10,
            patronId: patron1Id,
            bookTitleContains: "Domain");

        var loan = Assert.Single(result.Items);
        Assert.Equal("Domain-Driven Design", loan.BookTitle);
        Assert.Equal(patron1Id, loan.PatronId);
        Assert.Equal("Alice", loan.PatronName);
    }

    [Fact]
    public async Task GetPatronsAsync_AppliesPagingAndSearch()
    {
        var (db, _, _) = await SeedAsync(nameof(GetPatronsAsync_AppliesPagingAndSearch));
        var service = CreateService(db);

        var page = await service.GetPatronsAsync(pageNumber: 1, pageSize: 1, search: "bob");

        Assert.Equal(1, page.TotalCount);
        Assert.Equal(1, page.TotalPages);
        var patron = Assert.Single(page.Items);
        Assert.Equal("Bob", patron.Name);
    }

    private static LibraryReadService CreateService(LibraryDbContext db)
    {
        return new LibraryReadService(new EfPatronRepository(db), new EfLoanRepository(db));
    }
}
