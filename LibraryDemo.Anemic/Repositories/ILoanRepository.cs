using LibraryDemo.Anemic.Models;

namespace LibraryDemo.Anemic.Repositories;

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(int loanId);
    Task AddAsync(Loan loan);
    IQueryable<Loan> QueryNoTracking();
    Task<int> SaveChangesAsync();
}
