using System.Reflection;
using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Features.Loans;
using LibraryDemo.RichCqrs.Repositories;

namespace LibraryDemo.RichCqrs.Tests.Features.Loans;

public class ExtendLoanCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenLoanExists_ExtendsLoanAndPersistsChanges()
    {
        var patron = new Patron("Alice", "alice@example.com");
        var loan = patron.BorrowBook("Clean Code");
        SetLoanId(loan, 42);
        var originalDueDate = loan.DueDate;

        var repository = new SpyPatronRepository
        {
            PatronByLoanId = patron
        };
        var handler = new ExtendLoanCommandHandler(repository);

        var result = await handler.HandleAsync(new ExtendLoanCommand(42));

        Assert.Equal(42, result.LoanId);
        Assert.Equal(1, result.RenewalCount);
        Assert.Equal(loan.DueDate, result.NewDueDate);
        Assert.Equal(originalDueDate.AddDays(14), loan.DueDate);
        Assert.Equal(1, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenLoanOwnerNotFound_ThrowsInvalidOperationException()
    {
        var repository = new SpyPatronRepository();
        var handler = new ExtendLoanCommandHandler(repository);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(new ExtendLoanCommand(123)));

        Assert.Contains("No patron found", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    private static void SetLoanId(Loan loan, int loanId)
    {
        var idProperty = typeof(Loan).GetProperty(nameof(Loan.Id), BindingFlags.Instance | BindingFlags.Public)
            ?? throw new InvalidOperationException("Loan.Id property not found.");

        idProperty.SetValue(loan, loanId);
    }

    private sealed class SpyPatronRepository : IPatronRepository
    {
        public Patron? PatronByLoanId { get; init; }
        public int SaveChangesCallCount { get; private set; }

        public Task<Patron?> GetByIdWithLoansAsync(int patronId) => Task.FromResult<Patron?>(null);

        public Task<Patron?> GetByLoanIdWithLoansAsync(int loanId) => Task.FromResult(PatronByLoanId);

        public Task AddAsync(Patron patron) => Task.CompletedTask;

        public Task<bool> AnyAsync() => Task.FromResult(false);

        public Task<int> SaveChangesAsync()
        {
            SaveChangesCallCount++;
            return Task.FromResult(1);
        }
    }
}