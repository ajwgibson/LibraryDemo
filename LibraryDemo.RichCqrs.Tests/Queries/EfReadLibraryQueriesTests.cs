using LibraryDemo.RichCqrs.Data;
using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Queries;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.RichCqrs.Tests.Queries;

public class EfReadLibraryQueriesTests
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

        var patron1 = new Patron("Alice", "alice@example.com");
        var patron2 = new Patron("Bob", "bob@example.com");

        db.Patrons.AddRange(patron1, patron2);
        await db.SaveChangesAsync();

        var loan1 = patron1.BorrowBook("Clean Architecture");
        var loan2 = patron1.BorrowBook("Domain-Driven Design");
        var loan3 = patron2.BorrowBook("Refactoring");
        var loan4 = patron2.BorrowBook("Design Patterns");
        var loan5 = patron2.BorrowBook("The Pragmatic Programmer");

        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;
        db.Entry(loan1).Property(l => l.DueDate).CurrentValue = now.AddDays(-10);
        db.Entry(loan2).Property(l => l.DueDate).CurrentValue = now.AddDays(-6);
        db.Entry(loan2).Property(l => l.RenewalCount).CurrentValue = LoanRules.MaxRenewals;
        db.Entry(loan3).Property(l => l.DueDate).CurrentValue = now.AddDays(-2);
        db.Entry(loan5).Property(l => l.DueDate).CurrentValue = now.AddDays(-4);
        db.Entry(loan5).Property(l => l.ReturnedDate).CurrentValue = now.AddDays(-1);

        await db.SaveChangesAsync();

        return (db, patron1.Id, patron2.Id);
    }

    [Fact]
    public async Task GetDashboardAsync_ReturnsExpectedCounts()
    {
        var (db, _, _) = await SeedAsync(nameof(GetDashboardAsync_ReturnsExpectedCounts));
        var queries = new EfReadLibraryQueries(db);

        var dashboard = await queries.GetDashboardAsync();

        Assert.Equal(2, dashboard.PatronCount);
        Assert.Equal(4, dashboard.ActiveLoanCount);
        Assert.Equal(3, dashboard.OverdueLoanCount);
    }

    [Fact]
    public async Task GetOverdueLoansAsync_AppliesPatronAndBookFilters()
    {
        var (db, patron1Id, _) = await SeedAsync(nameof(GetOverdueLoansAsync_AppliesPatronAndBookFilters));
        var queries = new EfReadLibraryQueries(db);

        var result = await queries.GetOverdueLoansAsync(new OverdueLoansQuery(
            PageNumber: 1,
            PageSize: 10,
            PatronId: patron1Id,
            BookTitleContains: "Domain"));

        Assert.Equal(1, result.TotalCount);
        var loan = Assert.Single(result.Items);
        Assert.Equal("Domain-Driven Design", loan.BookTitle);
        Assert.Equal(patron1Id, loan.PatronId);
        Assert.Equal("Alice", loan.PatronName);
    }

    [Fact]
    public async Task GetOverdueLoansAsync_AppliesPagingAndReturnsStableOrdering()
    {
        var (db, _, _) = await SeedAsync(nameof(GetOverdueLoansAsync_AppliesPagingAndReturnsStableOrdering));
        var queries = new EfReadLibraryQueries(db);

        var page1 = await queries.GetOverdueLoansAsync(new OverdueLoansQuery(PageNumber: 1, PageSize: 2));
        var page2 = await queries.GetOverdueLoansAsync(new OverdueLoansQuery(PageNumber: 2, PageSize: 2));

        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.Equal(2, page1.Items.Count);
        Assert.Single(page2.Items);

        var lastDueDatePage1 = page1.Items.Last().DueDate;
        var firstDueDatePage2 = page2.Items.First().DueDate;
        Assert.True(lastDueDatePage1 <= firstDueDatePage2);
    }

    [Fact]
    public async Task GetPatronOptionsAsync_ReturnsAlphabeticalPatronChoices()
    {
        var (db, _, _) = await SeedAsync(nameof(GetPatronOptionsAsync_ReturnsAlphabeticalPatronChoices));
        var queries = new EfReadLibraryQueries(db);

        var patrons = await queries.GetPatronOptionsAsync();

        Assert.Equal(2, patrons.Count);
        Assert.Equal("Alice", patrons[0].Name);
        Assert.Equal("Bob", patrons[1].Name);
    }

    [Fact]
    public async Task GetActiveLoansAsync_ReturnsOnlyActiveLoansWithOverdueFlag()
    {
        var (db, _, _) = await SeedAsync(nameof(GetActiveLoansAsync_ReturnsOnlyActiveLoansWithOverdueFlag));
        var queries = new EfReadLibraryQueries(db);

        var loans = await queries.GetActiveLoansAsync(new ActiveLoansQuery());

        Assert.Equal(4, loans.TotalCount);
        Assert.Equal(1, loans.TotalPages);
        Assert.Equal(4, loans.Items.Count);
        Assert.Equal(3, loans.Items.Count(l => l.IsOverdue));
        Assert.All(loans.Items, loan => Assert.True(loan.LoanId > 0));
        Assert.Contains(loans.Items, loan => loan.PatronName == "Alice");
        Assert.Contains(loans.Items, loan => loan.PatronName == "Bob");

        var blockedLoan = Assert.Single(loans.Items, l => l.BookTitle == "Domain-Driven Design");
        Assert.Equal(LoanRules.MaxRenewals, blockedLoan.RenewalCount);
        Assert.False(blockedLoan.CanExtend);
        Assert.Equal(LoanRules.GetCannotExtendReason(blockedLoan.RenewalCount), blockedLoan.CannotExtendReason);

        Assert.All(
            loans.Items.Where(l => l.BookTitle != "Domain-Driven Design"),
            l => Assert.True(l.CanExtend));
    }

    [Fact]
    public async Task GetOverdueLoansAsync_ProjectsCanExtendFromRenewalCount()
    {
        var (db, _, _) = await SeedAsync(nameof(GetOverdueLoansAsync_ProjectsCanExtendFromRenewalCount));
        var queries = new EfReadLibraryQueries(db);

        var overdue = await queries.GetOverdueLoansAsync(new OverdueLoansQuery());

        var blockedLoan = Assert.Single(overdue.Items, l => l.BookTitle == "Domain-Driven Design");
        Assert.Equal(LoanRules.MaxRenewals, blockedLoan.RenewalCount);
        Assert.False(blockedLoan.CanExtend);
        Assert.Equal(LoanRules.GetCannotExtendReason(blockedLoan.RenewalCount), blockedLoan.CannotExtendReason);

        Assert.All(
            overdue.Items.Where(l => l.BookTitle != "Domain-Driven Design"),
            l => Assert.True(l.CanExtend));
    }

    [Fact]
    public async Task GetPatronsAsync_ReturnsPatronsWithLoanCounts()
    {
        var (db, patron1Id, patron2Id) = await SeedAsync(nameof(GetPatronsAsync_ReturnsPatronsWithLoanCounts));
        var queries = new EfReadLibraryQueries(db);

        var patrons = await queries.GetPatronsAsync(new PatronsQuery());

        Assert.Equal(2, patrons.TotalCount);
        Assert.Equal(1, patrons.TotalPages);
        Assert.Equal(2, patrons.Items.Count);

        var patron1 = patrons.Items.Single(p => p.PatronId == patron1Id);
        Assert.Equal(2, patron1.ActiveLoanCount);
        Assert.Equal(2, patron1.OverdueLoanCount);

        var patron2 = patrons.Items.Single(p => p.PatronId == patron2Id);
        Assert.Equal(2, patron2.ActiveLoanCount);
        Assert.Equal(1, patron2.OverdueLoanCount);
    }

    [Fact]
    public async Task GetActiveLoansAsync_AppliesPatronAndBookFilters()
    {
        var (db, patron1Id, _) = await SeedAsync(nameof(GetActiveLoansAsync_AppliesPatronAndBookFilters));
        var queries = new EfReadLibraryQueries(db);

        var loans = await queries.GetActiveLoansAsync(new ActiveLoansQuery(
            PageNumber: 1,
            PageSize: 10,
            PatronId: patron1Id,
            BookTitleContains: "Domain"));

        var loan = Assert.Single(loans.Items);
        Assert.Equal(patron1Id, loan.PatronId);
        Assert.Equal("Alice", loan.PatronName);
        Assert.Equal("Domain-Driven Design", loan.BookTitle);
    }

    [Fact]
    public async Task GetPatronsAsync_AppliesSearchFilter()
    {
        var (db, _, _) = await SeedAsync(nameof(GetPatronsAsync_AppliesSearchFilter));
        var queries = new EfReadLibraryQueries(db);

        var patrons = await queries.GetPatronsAsync(new PatronsQuery(
            PageNumber: 1,
            PageSize: 10,
            Search: "bob"));

        var patron = Assert.Single(patrons.Items);
        Assert.Equal("Bob", patron.Name);
    }

    [Fact]
    public async Task GetActiveLoansAsync_AppliesPaging()
    {
        var (db, _, _) = await SeedAsync(nameof(GetActiveLoansAsync_AppliesPaging));
        var queries = new EfReadLibraryQueries(db);

        var page1 = await queries.GetActiveLoansAsync(new ActiveLoansQuery(PageNumber: 1, PageSize: 2));
        var page2 = await queries.GetActiveLoansAsync(new ActiveLoansQuery(PageNumber: 2, PageSize: 2));

        Assert.Equal(4, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.Equal(2, page1.Items.Count);
        Assert.Equal(2, page2.Items.Count);
    }

    [Fact]
    public async Task GetPatronsAsync_AppliesPaging()
    {
        var (db, _, _) = await SeedAsync(nameof(GetPatronsAsync_AppliesPaging));
        var queries = new EfReadLibraryQueries(db);

        var page1 = await queries.GetPatronsAsync(new PatronsQuery(PageNumber: 1, PageSize: 1));
        var page2 = await queries.GetPatronsAsync(new PatronsQuery(PageNumber: 2, PageSize: 1));

        Assert.Equal(2, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.Single(page1.Items);
        Assert.Single(page2.Items);
    }

    [Fact]
    public async Task GetActiveLoansAsync_NormalizesInvalidPagingInputs()
    {
        var (db, _, _) = await SeedAsync(nameof(GetActiveLoansAsync_NormalizesInvalidPagingInputs));
        var queries = new EfReadLibraryQueries(db);

        var result = await queries.GetActiveLoansAsync(new ActiveLoansQuery(PageNumber: 0, PageSize: 1000));

        Assert.Equal(1, result.PageNumber);
        Assert.Equal(100, result.PageSize);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(4, result.Items.Count);
    }

    [Fact]
    public async Task GetPatronsAsync_WhenFilterMatchesNothing_ReturnsZeroPages()
    {
        var (db, _, _) = await SeedAsync(nameof(GetPatronsAsync_WhenFilterMatchesNothing_ReturnsZeroPages));
        var queries = new EfReadLibraryQueries(db);

        var result = await queries.GetPatronsAsync(new PatronsQuery(Search: "does-not-exist"));

        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task GetOverdueLoansAsync_WhenLessThanOneDayOverdue_ReturnsMinimumDaysOverdueAsOne()
    {
        var (db, _, _) = await SeedAsync(nameof(GetOverdueLoansAsync_WhenLessThanOneDayOverdue_ReturnsMinimumDaysOverdueAsOne));
        var targetLoan = await db.Loans.SingleAsync(l => l.BookTitle == "Refactoring");
        db.Entry(targetLoan).Property(l => l.DueDate).CurrentValue = DateTime.UtcNow.AddHours(-6);
        await db.SaveChangesAsync();

        var queries = new EfReadLibraryQueries(db);
        var result = await queries.GetOverdueLoansAsync(new OverdueLoansQuery(BookTitleContains: "Refactoring"));

        var loan = Assert.Single(result.Items);
        Assert.Equal(1, loan.DaysOverdue);
    }
}
