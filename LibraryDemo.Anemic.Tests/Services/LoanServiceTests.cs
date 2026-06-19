
// =============================================================================
// Rule 3 Tests: A loan can only be extended a maximum of 2 times.
//
// ANEMIC style: logic lives in LoanService, a procedural class that depends on
// LibraryDbContext.  Even though we test a single rule, the test must:
//   1. Create a unique in-memory database.
//   2. Seed a Patron + Loan with the exact EF Core entity graph.
//   3. Instantiate LoanService with the DbContext.
//   4. Then finally call the method under test.
// The infrastructure setup is unavoidable – it is inherent to the design.
// =============================================================================

using LibraryDemo.Anemic.Data;
using LibraryDemo.Anemic.Models;
using LibraryDemo.Anemic.Repositories;
using LibraryDemo.Anemic.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Tests;

public class LoanServiceTests
{
    // ── helpers ──────────────────────────────────────────────────────────────

    /// Each test gets its own isolated in-memory database to avoid state leaking
    /// between tests – a common friction point when testing data-dependent services.
    private static LibraryDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new LibraryDbContext(options);
    }

    /// Seeds one Patron with one Loan that already has the given renewal count.
    private static async Task<(LibraryDbContext db, int loanId)> SeedPatronWithLoanAsync(
        string dbName, int renewalCount)
    {
        var db = CreateDbContext(dbName);

        var patron = new Patron { Name = "Alice", Email = "alice@example.com" };
        db.Patrons.Add(patron);
        await db.SaveChangesAsync();

        var loan = new Loan
        {
            PatronId = patron.Id,
            BookTitle = "Clean Code",
            BorrowedDate = DateTime.UtcNow.AddDays(-7),
            DueDate = DateTime.UtcNow.AddDays(7),
            RenewalCount = renewalCount
        };
        db.Loans.Add(loan);
        await db.SaveChangesAsync();

        return (db, loan.Id);
    }

    // ── tests ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ExtendLoanAsync_FirstExtension_SucceedsAndIncrementsRenewalCount()
    {
        // Arrange – must set up the full infrastructure stack before any logic runs
        var (db, loanId) = await SeedPatronWithLoanAsync(
            nameof(ExtendLoanAsync_FirstExtension_SucceedsAndIncrementsRenewalCount),
            renewalCount: 0);
        var service = new LoanService(new EfPatronRepository(db), new EfLoanRepository(db));

        // Act
        var result = await service.ExtendLoanAsync(loanId);

        // Assert
        Assert.Equal(1, result.RenewalCount);
    }

    [Fact]
    public async Task ExtendLoanAsync_SecondExtension_SucceedsAndIncrementsRenewalCount()
    {
        // Arrange
        var (db, loanId) = await SeedPatronWithLoanAsync(
            nameof(ExtendLoanAsync_SecondExtension_SucceedsAndIncrementsRenewalCount),
            renewalCount: 1);
        var service = new LoanService(new EfPatronRepository(db), new EfLoanRepository(db));

        // Act
        var result = await service.ExtendLoanAsync(loanId);

        // Assert
        Assert.Equal(2, result.RenewalCount);
    }

    [Fact]
    public async Task ExtendLoanAsync_ThirdExtension_ThrowsInvalidOperationException()
    {
        // Arrange – two renewals already used; service must reject the third
        var (db, loanId) = await SeedPatronWithLoanAsync(
            nameof(ExtendLoanAsync_ThirdExtension_ThrowsInvalidOperationException),
            renewalCount: 2);
        var service = new LoanService(new EfPatronRepository(db), new EfLoanRepository(db));

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ExtendLoanAsync(loanId));

        Assert.Contains("maximum renewals", ex.Message);
    }

    [Fact]
    public async Task ExtendLoanAsync_ThirdExtension_DoesNotMutateDueDate()
    {
        // Arrange
        var (db, loanId) = await SeedPatronWithLoanAsync(
            nameof(ExtendLoanAsync_ThirdExtension_DoesNotMutateDueDate),
            renewalCount: 2);

        var originalDueDate = (await db.Loans.FindAsync(loanId))!.DueDate;
        var service = new LoanService(new EfPatronRepository(db), new EfLoanRepository(db));

        // Act – swallow the expected exception
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ExtendLoanAsync(loanId));

        // Assert – database must be unchanged
        var loan = await db.Loans.FindAsync(loanId);
        Assert.Equal(originalDueDate, loan!.DueDate);
    }
}
