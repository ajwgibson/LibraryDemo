using LibraryDemo.Anemic.Models;

namespace LibraryDemo.Anemic.Repositories;

public interface IPatronRepository
{
    Task<Patron?> GetByIdWithLoansAsync(int patronId);
    Task<Patron?> GetByLoanIdWithLoansAsync(int loanId);
    Task AddAsync(Patron patron);
    Task<bool> AnyAsync();
    IQueryable<Patron> QueryNoTracking();
    Task<int> SaveChangesAsync();
}
