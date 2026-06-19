using LibraryDemo.Anemic.Data;
using LibraryDemo.Anemic.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Repositories;

public class EfLoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public EfLoanRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public Task<Loan?> GetByIdAsync(int loanId)
    {
        return _db.Loans.FindAsync(loanId).AsTask();
    }

    public Task AddAsync(Loan loan)
    {
        _db.Loans.Add(loan);
        return Task.CompletedTask;
    }

    public IQueryable<Loan> QueryNoTracking()
    {
        return _db.Loans.AsNoTracking();
    }

    public Task<int> SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }
}
