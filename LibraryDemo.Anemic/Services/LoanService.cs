using LibraryDemo.Anemic.Models;
using LibraryDemo.Anemic.Repositories;

namespace LibraryDemo.Anemic.Services;

public class LoanService
{
    private readonly IPatronRepository _patronRepository;
    private readonly ILoanRepository _loanRepository;

    public LoanService(IPatronRepository patronRepository, ILoanRepository loanRepository)
    {
        _patronRepository = patronRepository;
        _loanRepository = loanRepository;
    }

    public async Task<Loan> BorrowBookAsync(int patronId, string bookTitle)
    {
        var patron = await _patronRepository.GetByIdWithLoansAsync(patronId)
            ?? throw new InvalidOperationException($"Patron {patronId} not found.");

        var activeLoans = patron.Loans
            .Where(l => l.ReturnedDate == null)
            .ToList();

        if (activeLoans.Count >= LoanPolicies.MaxActiveLoans)
            throw new InvalidOperationException(
                $"Patron cannot borrow: already has {activeLoans.Count} active loans (limit is {LoanPolicies.MaxActiveLoans}).");

        var now = DateTime.UtcNow;
        var hasOverdueLoans = activeLoans.Any(l => l.DueDate < now);

        if (hasOverdueLoans)
            throw new InvalidOperationException(
                "Patron cannot borrow: one or more active loans are overdue.");

        var loan = new Loan
        {
            PatronId = patronId,
            BookTitle = bookTitle,
            BorrowedDate = now,
            DueDate = now.AddDays(LoanPolicies.LoanPeriodDays),
            RenewalCount = 0
        };

        await _loanRepository.AddAsync(loan);
        await _loanRepository.SaveChangesAsync();

        return loan;
    }

    public async Task<Loan> ExtendLoanAsync(int loanId)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId)
            ?? throw new InvalidOperationException($"Loan {loanId} not found.");

        var extensionPolicy = LoanPolicies.EvaluateExtension(loan.ReturnedDate == null, loan.RenewalCount);
        if (!extensionPolicy.CanExtend)
            throw new InvalidOperationException(extensionPolicy.Reason ?? "Loan cannot be extended.");

        loan.DueDate = loan.DueDate.AddDays(LoanPolicies.LoanPeriodDays);
        loan.RenewalCount++;

        await _loanRepository.SaveChangesAsync();

        return loan;
    }
}
