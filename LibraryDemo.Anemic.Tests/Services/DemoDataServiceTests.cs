using LibraryDemo.Anemic.Data;
using LibraryDemo.Anemic.Models;
using LibraryDemo.Anemic.Repositories;
using LibraryDemo.Anemic.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Tests;

public class DemoDataServiceTests
{
    private static LibraryDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        return new LibraryDbContext(options);
    }

    [Fact]
    public async Task SeedAsync_WhenDataAlreadyExists_DoesNotSeed()
    {
        var db = CreateDbContext(nameof(SeedAsync_WhenDataAlreadyExists_DoesNotSeed));
        db.Patrons.Add(new Patron { Name = "Existing", Email = "existing@example.com" });
        await db.SaveChangesAsync();

        var service = new DemoDataService(new EfPatronRepository(db), new EfLoanRepository(db));

        var result = await service.SeedAsync();

        Assert.False(result.DataWasSeeded);
        Assert.Equal(0, result.PatronsCreated);
        Assert.Equal(0, result.LoansCreated);
    }

    [Fact]
    public async Task SeedAsync_WhenEmpty_SeedsPatronsAndLoans()
    {
        var db = CreateDbContext(nameof(SeedAsync_WhenEmpty_SeedsPatronsAndLoans));
        var service = new DemoDataService(new EfPatronRepository(db), new EfLoanRepository(db));

        var result = await service.SeedAsync();

        Assert.True(result.DataWasSeeded);
        Assert.Equal(10, result.PatronsCreated);
        Assert.Equal(13, result.LoansCreated);

        var patrons = await db.Patrons.AsNoTracking().ToListAsync();
        var loans = await db.Loans.AsNoTracking().ToListAsync();

        Assert.Equal(10, patrons.Count);
        Assert.Equal(13, loans.Count);
        Assert.Equal(3, loans.Count(l => l.ReturnedDate == null && l.DueDate < DateTime.UtcNow));
    }
}
