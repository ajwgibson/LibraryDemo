using LibraryDemo.Anemic.Data;
using LibraryDemo.Anemic.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Repositories;

public class EfPatronRepository : IPatronRepository
{
    private readonly LibraryDbContext _db;

    public EfPatronRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public Task<Patron?> GetByIdWithLoansAsync(int patronId)
    {
        return _db.Patrons
            .Include(p => p.Loans)
            .FirstOrDefaultAsync(p => p.Id == patronId);
    }

    public Task<Patron?> GetByLoanIdWithLoansAsync(int loanId)
    {
        return _db.Patrons
            .Include(p => p.Loans)
            .FirstOrDefaultAsync(p => p.Loans.Any(l => l.Id == loanId));
    }

    public Task AddAsync(Patron patron)
    {
        _db.Patrons.Add(patron);
        return Task.CompletedTask;
    }

    public Task<bool> AnyAsync()
    {
        return _db.Patrons.AsNoTracking().AnyAsync();
    }

    public IQueryable<Patron> QueryNoTracking()
    {
        return _db.Patrons.AsNoTracking();
    }

    public Task<int> SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }
}
