using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Repositories;

namespace LibraryDemo.RichCqrs.Features.Setup;

public record SeedDemoDataCommand();

public record SeedDemoDataResult(bool DataWasSeeded, int PatronsCreated, int LoansCreated);

public class SeedDemoDataCommandHandler
{
    private readonly IPatronRepository _patronRepository;

    public SeedDemoDataCommandHandler(IPatronRepository patronRepository)
    {
        _patronRepository = patronRepository;
    }

    public async Task<SeedDemoDataResult> HandleAsync(SeedDemoDataCommand _)
    {
        if (await _patronRepository.AnyAsync())
            return new SeedDemoDataResult(false, 0, 0);

        var now = DateTime.UtcNow;
        var patrons = new[]
        {
            new Patron("Alice", "alice@example.com"),
            new Patron("Bob", "bob@example.com"),
            new Patron("Charlie", "charlie@example.com"),
            new Patron("Diana", "diana@example.com"),
            new Patron("Ethan", "ethan@example.com"),
            new Patron("Fatima", "fatima@example.com"),
            new Patron("George", "george@example.com"),
            new Patron("Hannah", "hannah@example.com"),
            new Patron("Ivan", "ivan@example.com"),
            new Patron("Jasmine", "jasmine@example.com")
        };

        foreach (var patron in patrons)
            await _patronRepository.AddAsync(patron);

        await _patronRepository.SaveChangesAsync();

        var loansCreated = 0;

        patrons[0].BorrowBook("Clean Code");
        patrons[0].BorrowBook("Pragmatic Programmer");
        loansCreated += 2;

        patrons[1].BorrowBook("Domain-Driven Design");
        patrons[1].BorrowBook("Refactoring");
        loansCreated += 2;

        patrons[2].BorrowBook("The Mythical Man-Month");
        loansCreated++;

        patrons[3].BorrowBook("Design Patterns");
        loansCreated++;

        patrons[4].SeedLoan("Working Effectively with Legacy Code", now.AddDays(-30), now.AddDays(-16));
        loansCreated++;

        patrons[5].BorrowBook("Clean Architecture");
        loansCreated++;

        patrons[6].SeedLoan("Peopleware", now.AddDays(-26), now.AddDays(-12));
        loansCreated++;

        patrons[7].BorrowBook("Accelerate");
        patrons[7].BorrowBook("Team Topologies");
        loansCreated += 2;

        patrons[8].SeedLoan("Continuous Delivery", now.AddDays(-20), now.AddDays(-6));
        loansCreated++;

        patrons[9].BorrowBook("Soft Skills");
        loansCreated++;

        await _patronRepository.SaveChangesAsync();

        return new SeedDemoDataResult(true, patrons.Length, loansCreated);
    }
}
