using LibraryDemo.RichCqrs.Domain;

namespace LibraryDemo.RichCqrs.Repositories;

public interface IPatronRepository
{
    Task<Patron?> GetByIdWithLoansAsync(int patronId);
    Task<Patron?> GetByLoanIdWithLoansAsync(int loanId);
    Task AddAsync(Patron patron);
    Task<bool> AnyAsync();
    Task<int> SaveChangesAsync();
}
