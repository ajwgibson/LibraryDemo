using LibraryDemo.RichCqrs.Data;
using LibraryDemo.RichCqrs.Domain;
using LibraryDemo.RichCqrs.Queries.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.RichCqrs.Queries;

public class EfReadLibraryQueries : IReadLibraryQueries
{
    private readonly LibraryDbContext _db;

    public EfReadLibraryQueries(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<LibraryDashboardReadModel> GetDashboardAsync()
    {
        var now = DateTime.UtcNow;

        var patronCount = await _db.Patrons
            .AsNoTracking()
            .CountAsync();

        var activeLoanCount = await _db.Loans
            .AsNoTracking()
            .CountAsync(l => l.ReturnedDate == null);

        var overdueLoanCount = await _db.Loans
            .AsNoTracking()
            .CountAsync(l => l.ReturnedDate == null && l.DueDate < now);

        return new LibraryDashboardReadModel(patronCount, activeLoanCount, overdueLoanCount);
    }

    public async Task<PagedActiveLoansReadModel> GetActiveLoansAsync(ActiveLoansQuery query)
    {
        var now = DateTime.UtcNow;
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var activeLoansQuery = _db.Loans
            .AsNoTracking()
            .Where(l => l.ReturnedDate == null);

        if (query.PatronId.HasValue)
            activeLoansQuery = activeLoansQuery.Where(l => l.PatronId == query.PatronId.Value);

        if (!string.IsNullOrWhiteSpace(query.BookTitleContains))
        {
            var search = query.BookTitleContains.Trim();
            activeLoansQuery = activeLoansQuery.Where(l => l.BookTitle.Contains(search));
        }

        var totalCount = await activeLoansQuery.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var activeLoanRows = await activeLoansQuery
            .Join(
                _db.Patrons.AsNoTracking(),
                loan => loan.PatronId,
                patron => patron.Id,
                (loan, patron) => new { loan, patron.Name })
            .OrderBy(l => l.loan.DueDate)
            .ThenBy(l => l.loan.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new
            {
                l.loan.Id,
                l.loan.PatronId,
                l.Name,
                l.loan.BookTitle,
                l.loan.DueDate,
                l.loan.RenewalCount
            })
            .ToListAsync();

        var items = activeLoanRows
            .Select(l =>
            {
                var extensionPolicy = LoanRules.EvaluateExtension(isActive: true, l.RenewalCount);

                return new ActiveLoanReadModel(
                    l.Id,
                    l.PatronId,
                    l.Name,
                    l.BookTitle,
                    l.DueDate,
                    l.DueDate < now,
                    l.RenewalCount,
                    extensionPolicy.CanExtend,
                    extensionPolicy.Reason);
            })
            .ToList();

        return new PagedActiveLoansReadModel(items, totalCount, pageNumber, pageSize, totalPages);
    }

    public async Task<PagedPatronsReadModel> GetPatronsAsync(PatronsQuery query)
    {
        var now = DateTime.UtcNow;
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var patronsQuery = _db.Patrons
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            patronsQuery = patronsQuery
                .Where(p => p.Name.Contains(search) || p.Email.Contains(search));
        }

        var totalCount = await patronsQuery.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await patronsQuery
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatronReadModel(
                p.Id,
                p.Name,
                p.Email,
                _db.Loans.Count(l => l.PatronId == p.Id && l.ReturnedDate == null),
                _db.Loans.Count(l => l.PatronId == p.Id && l.ReturnedDate == null && l.DueDate < now)))
            .ToListAsync();

        return new PagedPatronsReadModel(items, totalCount, pageNumber, pageSize, totalPages);
    }

    public async Task<IReadOnlyList<PatronOptionReadModel>> GetPatronOptionsAsync()
    {
        return await _db.Patrons
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Select(p => new PatronOptionReadModel(p.Id, p.Name, p.Email))
            .ToListAsync();
    }

    public async Task<PagedOverdueLoansReadModel> GetOverdueLoansAsync(OverdueLoansQuery query)
    {
        var now = DateTime.UtcNow;
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var overdueLoanQuery = _db.Loans
            .AsNoTracking()
            .Where(l => l.ReturnedDate == null && l.DueDate < now);

        if (query.PatronId.HasValue)
            overdueLoanQuery = overdueLoanQuery.Where(l => l.PatronId == query.PatronId.Value);

        if (!string.IsNullOrWhiteSpace(query.BookTitleContains))
        {
            var search = query.BookTitleContains.Trim();
            overdueLoanQuery = overdueLoanQuery.Where(l => l.BookTitle.Contains(search));
        }

        var totalCount = await overdueLoanQuery.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var overdueLoanRows = await overdueLoanQuery
            .Join(
                _db.Patrons.AsNoTracking(),
                loan => loan.PatronId,
                patron => patron.Id,
                (loan, patron) => new { loan, patron.Name })
            .OrderBy(l => l.loan.DueDate)
            .ThenBy(l => l.loan.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new
            {
                l.loan.Id,
                l.loan.PatronId,
                l.Name,
                l.loan.BookTitle,
                l.loan.DueDate,
                l.loan.RenewalCount
            })
            .ToListAsync();

        var overdueLoans = overdueLoanRows
            .Select(l =>
            {
                var extensionPolicy = LoanRules.EvaluateExtension(isActive: true, l.RenewalCount);

                return new OverdueLoanReadModel(
                    l.Id,
                    l.PatronId,
                    l.Name,
                    l.BookTitle,
                    l.DueDate,
                    Math.Max(1, (int)Math.Floor((now - l.DueDate).TotalDays)),
                    l.RenewalCount,
                    extensionPolicy.CanExtend,
                    extensionPolicy.Reason);
            })
            .ToList();

        return new PagedOverdueLoansReadModel(overdueLoans, totalCount, pageNumber, pageSize, totalPages);
    }
}
