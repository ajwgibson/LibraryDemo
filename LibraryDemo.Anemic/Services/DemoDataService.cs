using LibraryDemo.Anemic.Models;
using LibraryDemo.Anemic.Repositories;

namespace LibraryDemo.Anemic.Services;

public class DemoDataService
{
    private readonly IPatronRepository _patronRepository;
    private readonly ILoanRepository _loanRepository;

    public DemoDataService(IPatronRepository patronRepository, ILoanRepository loanRepository)
    {
        _patronRepository = patronRepository;
        _loanRepository = loanRepository;
    }

    public async Task<SeedDemoDataResult> SeedAsync()
    {
        if (await _patronRepository.AnyAsync())
            return new SeedDemoDataResult(false, 0, 0);

        var now = DateTime.UtcNow;
        var patrons = new[]
        {
            new Patron { Name = "Alice", Email = "alice@example.com" },
            new Patron { Name = "Bob", Email = "bob@example.com" },
            new Patron { Name = "Charlie", Email = "charlie@example.com" },
            new Patron { Name = "Diana", Email = "diana@example.com" },
            new Patron { Name = "Ethan", Email = "ethan@example.com" },
            new Patron { Name = "Fatima", Email = "fatima@example.com" },
            new Patron { Name = "George", Email = "george@example.com" },
            new Patron { Name = "Hannah", Email = "hannah@example.com" },
            new Patron { Name = "Ivan", Email = "ivan@example.com" },
            new Patron { Name = "Jasmine", Email = "jasmine@example.com" }
        };

        foreach (var patron in patrons)
            await _patronRepository.AddAsync(patron);

        await _patronRepository.SaveChangesAsync();

        var loansCreated = 0;

        loansCreated += await AddCurrentLoanAsync(patrons[0].Id, "Clean Code", now);
        loansCreated += await AddCurrentLoanAsync(patrons[0].Id, "Pragmatic Programmer", now);

        loansCreated += await AddCurrentLoanAsync(patrons[1].Id, "Domain-Driven Design", now);
        loansCreated += await AddCurrentLoanAsync(patrons[1].Id, "Refactoring", now);

        loansCreated += await AddCurrentLoanAsync(patrons[2].Id, "The Mythical Man-Month", now);

        loansCreated += await AddCurrentLoanAsync(patrons[3].Id, "Design Patterns", now);

        loansCreated += await AddSeedLoanAsync(
            patrons[4].Id,
            "Working Effectively with Legacy Code",
            now.AddDays(-30),
            now.AddDays(-16));

        loansCreated += await AddCurrentLoanAsync(patrons[5].Id, "Clean Architecture", now);

        loansCreated += await AddSeedLoanAsync(
            patrons[6].Id,
            "Peopleware",
            now.AddDays(-26),
            now.AddDays(-12));

        loansCreated += await AddCurrentLoanAsync(patrons[7].Id, "Accelerate", now);
        loansCreated += await AddCurrentLoanAsync(patrons[7].Id, "Team Topologies", now);

        loansCreated += await AddSeedLoanAsync(
            patrons[8].Id,
            "Continuous Delivery",
            now.AddDays(-20),
            now.AddDays(-6));

        loansCreated += await AddCurrentLoanAsync(patrons[9].Id, "Soft Skills", now);

        await _loanRepository.SaveChangesAsync();

        return new SeedDemoDataResult(true, patrons.Length, loansCreated);
    }

    private async Task<int> AddCurrentLoanAsync(int patronId, string title, DateTime now)
    {
        var loan = new Loan
        {
            PatronId = patronId,
            BookTitle = title,
            BorrowedDate = now,
            DueDate = now.AddDays(LoanPolicies.LoanPeriodDays),
            RenewalCount = 0
        };

        await _loanRepository.AddAsync(loan);
        return 1;
    }

    private async Task<int> AddSeedLoanAsync(int patronId, string title, DateTime borrowedDateUtc, DateTime dueDateUtc)
    {
        var loan = new Loan
        {
            PatronId = patronId,
            BookTitle = title,
            BorrowedDate = borrowedDateUtc,
            DueDate = dueDateUtc,
            RenewalCount = 0
        };

        await _loanRepository.AddAsync(loan);
        return 1;
    }
}
