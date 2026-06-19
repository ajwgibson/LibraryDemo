using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Features.Loans;
using LibraryDemo.RichCqrs.Repositories;

namespace LibraryDemo.RichCqrs.Tests.Features.Loans;

public class BorrowBookCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenPatronExists_BorrowsBookAndPersistsChanges()
    {
        var patron = new Patron("Alice", "alice@example.com");
        var repository = new SpyPatronRepository
        {
            PatronById = patron
        };
        var handler = new BorrowBookCommandHandler(repository);

        var result = await handler.HandleAsync(new BorrowBookCommand(1, "Clean Code"));

        Assert.Single(patron.Loans);
        Assert.Equal(1, repository.SaveChangesCallCount);
        Assert.Equal("Clean Code", patron.Loans.Single().BookTitle);
        Assert.Equal(patron.Loans.Single().DueDate, result.DueDate);
    }

    [Fact]
    public async Task HandleAsync_WhenPatronDoesNotExist_ThrowsInvalidOperationException()
    {
        var repository = new SpyPatronRepository();
        var handler = new BorrowBookCommandHandler(repository);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(new BorrowBookCommand(999, "Clean Code")));

        Assert.Contains("not found", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    private sealed class SpyPatronRepository : IPatronRepository
    {
        public Patron? PatronById { get; init; }
        public int SaveChangesCallCount { get; private set; }

        public Task<Patron?> GetByIdWithLoansAsync(int patronId) => Task.FromResult(PatronById);

        public Task<Patron?> GetByLoanIdWithLoansAsync(int loanId) => Task.FromResult<Patron?>(null);

        public Task AddAsync(Patron patron) => Task.CompletedTask;

        public Task<bool> AnyAsync() => Task.FromResult(false);

        public Task<int> SaveChangesAsync()
        {
            SaveChangesCallCount++;
            return Task.FromResult(1);
        }
    }
}