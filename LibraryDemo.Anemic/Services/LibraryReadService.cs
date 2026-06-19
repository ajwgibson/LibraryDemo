using LibraryDemo.Anemic.Repositories;
using LibraryDemo.Anemic.Services.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryDemo.Anemic.Services;

public class LibraryReadService
{
    private readonly IPatronRepository _patronRepository;
    private readonly ILoanRepository _loanRepository;

    public LibraryReadService(IPatronRepository patronRepository, ILoanRepository loanRepository)
    {
        _patronRepository = patronRepository;
        _loanRepository = loanRepository;
    }

    public async Task<LibraryDashboardReadModel> GetDashboardAsync()
    {
        var now = DateTime.UtcNow;

        var patronCount = await _patronRepository.QueryNoTracking().CountAsync();
        var activeLoanCount = await _loanRepository.QueryNoTracking().CountAsync(l => l.ReturnedDate == null);
        var overdueLoanCount = await _loanRepository.QueryNoTracking()
            .CountAsync(l => l.ReturnedDate == null && l.DueDate < now);

        return new LibraryDashboardReadModel(patronCount, activeLoanCount, overdueLoanCount);
    }

    public async Task<IReadOnlyList<PatronOptionReadModel>> GetPatronOptionsAsync()
    {
        return await _patronRepository.QueryNoTracking()
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Select(p => new PatronOptionReadModel(p.Id, p.Name, p.Email))
            .ToListAsync();
    }

    public async Task<PagedPatronsReadModel> GetPatronsAsync(int pageNumber = 1, int pageSize = 10, string? search = null)
    {
        var now = DateTime.UtcNow;
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var patrons = _patronRepository.QueryNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();
            patrons = patrons.Where(p => p.Name.Contains(searchTerm) || p.Email.Contains(searchTerm));
        }

        var totalCount = await patrons.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await patrons
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatronReadModel(
                p.Id,
                p.Name,
                p.Email,
                _loanRepository.QueryNoTracking().Count(l => l.PatronId == p.Id && l.ReturnedDate == null),
                _loanRepository.QueryNoTracking().Count(l => l.PatronId == p.Id && l.ReturnedDate == null && l.DueDate < now)))
            .ToListAsync();

        return new PagedPatronsReadModel(items, totalCount, pageNumber, pageSize, totalPages);
    }

    public async Task<PagedActiveLoansReadModel> GetActiveLoansAsync(
        int pageNumber = 1,
        int pageSize = 10,
        int? patronId = null,
        string? bookTitleContains = null)
    {
        var now = DateTime.UtcNow;
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var activeLoans = _loanRepository.QueryNoTracking()
            .Where(l => l.ReturnedDate == null);

        if (patronId.HasValue)
            activeLoans = activeLoans.Where(l => l.PatronId == patronId.Value);

        if (!string.IsNullOrWhiteSpace(bookTitleContains))
        {
            var searchTerm = bookTitleContains.Trim();
            activeLoans = activeLoans.Where(l => l.BookTitle.Contains(searchTerm));
        }

        var totalCount = await activeLoans.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var activeLoanRows = await activeLoans
            .Join(
                _patronRepository.QueryNoTracking(),
                loan => loan.PatronId,
                patron => patron.Id,
                (loan, patron) => new { loan, patron.Name })
            .OrderBy(x => x.loan.DueDate)
            .ThenBy(x => x.loan.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.loan.Id,
                x.loan.PatronId,
                x.Name,
                x.loan.BookTitle,
                x.loan.DueDate,
                x.loan.RenewalCount
            })
            .ToListAsync();

        var items = activeLoanRows
            .Select(l =>
            {
                var extensionPolicy = LoanPolicies.EvaluateExtension(isActive: true, l.RenewalCount);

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

    public async Task<PagedOverdueLoansReadModel> GetOverdueLoansAsync(
        int pageNumber = 1,
        int pageSize = 10,
        int? patronId = null,
        string? bookTitleContains = null)
    {
        var now = DateTime.UtcNow;
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var overdueLoans = _loanRepository.QueryNoTracking()
            .Where(l => l.ReturnedDate == null && l.DueDate < now);

        if (patronId.HasValue)
            overdueLoans = overdueLoans.Where(l => l.PatronId == patronId.Value);

        if (!string.IsNullOrWhiteSpace(bookTitleContains))
        {
            var searchTerm = bookTitleContains.Trim();
            overdueLoans = overdueLoans.Where(l => l.BookTitle.Contains(searchTerm));
        }

        var totalCount = await overdueLoans.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var overdueLoanRows = await overdueLoans
            .Join(
                _patronRepository.QueryNoTracking(),
                loan => loan.PatronId,
                patron => patron.Id,
                (loan, patron) => new { loan, patron.Name })
            .OrderBy(x => x.loan.DueDate)
            .ThenBy(x => x.loan.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.loan.Id,
                x.loan.PatronId,
                x.Name,
                x.loan.BookTitle,
                x.loan.DueDate,
                x.loan.RenewalCount
            })
            .ToListAsync();

        var items = overdueLoanRows
            .Select(l =>
            {
                var extensionPolicy = LoanPolicies.EvaluateExtension(isActive: true, l.RenewalCount);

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

        return new PagedOverdueLoansReadModel(items, totalCount, pageNumber, pageSize, totalPages);
    }
}
