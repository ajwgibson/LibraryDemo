using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Features.Setup;
using LibraryDemo.RichCqrs.Repositories;

namespace LibraryDemo.RichCqrs.Tests.Features.Setup;

public class SeedDemoDataCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenDataAlreadyExists_DoesNotSeed()
    {
        var repository = new SpyPatronRepository
        {
            AnyResult = true
        };
        var handler = new SeedDemoDataCommandHandler(repository);

        var result = await handler.HandleAsync(new SeedDemoDataCommand());

        Assert.False(result.DataWasSeeded);
        Assert.Equal(0, result.PatronsCreated);
        Assert.Equal(0, result.LoansCreated);
        Assert.Empty(repository.AddedPatrons);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_WhenNoDataExists_SeedsPatronsAndLoans()
    {
        var repository = new SpyPatronRepository();
        var handler = new SeedDemoDataCommandHandler(repository);

        var result = await handler.HandleAsync(new SeedDemoDataCommand());

        Assert.True(result.DataWasSeeded);
        Assert.Equal(10, result.PatronsCreated);
        Assert.Equal(13, result.LoansCreated);
        Assert.Equal(10, repository.AddedPatrons.Count);
        Assert.Equal(2, repository.SaveChangesCallCount);
        Assert.Equal(13, repository.AddedPatrons.Sum(p => p.Loans.Count));
        Assert.Equal(3, repository.AddedPatrons.Sum(p => p.Loans.Count(l => l.IsOverdue)));
    }

    private sealed class SpyPatronRepository : IPatronRepository
    {
        public bool AnyResult { get; init; }
        public List<Patron> AddedPatrons { get; } = [];
        public int SaveChangesCallCount { get; private set; }

        public Task<Patron?> GetByIdWithLoansAsync(int patronId) => Task.FromResult<Patron?>(null);

        public Task<Patron?> GetByLoanIdWithLoansAsync(int loanId) => Task.FromResult<Patron?>(null);

        public Task AddAsync(Patron patron)
        {
            AddedPatrons.Add(patron);
            return Task.CompletedTask;
        }

        public Task<bool> AnyAsync() => Task.FromResult(AnyResult);

        public Task<int> SaveChangesAsync()
        {
            SaveChangesCallCount++;
            return Task.FromResult(1);
        }
    }
}