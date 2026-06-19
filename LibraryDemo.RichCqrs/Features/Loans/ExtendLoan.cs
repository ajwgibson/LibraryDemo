using LibraryDemo.RichCqrs.Repositories;

namespace LibraryDemo.RichCqrs.Features.Loans;

// ── Command DTO ──────────────────────────────────────────────────────────────

public record ExtendLoanCommand(int LoanId);

public record ExtendLoanResult(int LoanId, DateTime NewDueDate, int RenewalCount);

// ── Handler ─────────────────────────────────────────────────────────────────

public class ExtendLoanCommandHandler
{
    private readonly IPatronRepository _patronRepository;

    public ExtendLoanCommandHandler(IPatronRepository patronRepository)
    {
        _patronRepository = patronRepository;
    }

    public async Task<ExtendLoanResult> HandleAsync(ExtendLoanCommand command)
    {
        // Fetch the Patron aggregate root that owns this loan
        var patron = await _patronRepository.GetByLoanIdWithLoansAsync(command.LoanId)
            ?? throw new InvalidOperationException($"No patron found for loan {command.LoanId}.");

        var loan = patron.Loans.First(l => l.Id == command.LoanId);

        // All validation and invariant enforcement is in the domain
        loan.Extend();

        await _patronRepository.SaveChangesAsync();

        return new ExtendLoanResult(loan.Id, loan.DueDate, loan.RenewalCount);
    }
}
