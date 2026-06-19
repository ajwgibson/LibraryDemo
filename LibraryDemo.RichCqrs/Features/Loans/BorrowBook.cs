using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Repositories;

namespace LibraryDemo.RichCqrs.Features.Loans;

// ── Command DTO ──────────────────────────────────────────────────────────────

public record BorrowBookCommand(int PatronId, string BookTitle);

public record BorrowBookResult(int LoanId, DateTime DueDate);

// ── Handler ─────────────────────────────────────────────────────────────────

public class BorrowBookCommandHandler
{
    private readonly IPatronRepository _patronRepository;

    public BorrowBookCommandHandler(IPatronRepository patronRepository)
    {
        _patronRepository = patronRepository;
    }

    public async Task<BorrowBookResult> HandleAsync(BorrowBookCommand command)
    {
        var patron = await _patronRepository.GetByIdWithLoansAsync(command.PatronId)
            ?? throw new InvalidOperationException($"Patron {command.PatronId} not found.");

        // All validation and invariant enforcement is in the domain
        var loan = patron.BorrowBook(command.BookTitle);

        await _patronRepository.SaveChangesAsync();

        return new BorrowBookResult(loan.Id, loan.DueDate);
    }
}
