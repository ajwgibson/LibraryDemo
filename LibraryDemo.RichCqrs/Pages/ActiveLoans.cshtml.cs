using LibraryDemo.RichCqrs.Queries;
using LibraryDemo.RichCqrs.Queries.ReadModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.RichCqrs.Pages;

public class ActiveLoansModel : PageModel
{
    private readonly IReadLibraryQueries _readLibraryQueries;

    public ActiveLoansModel(IReadLibraryQueries readLibraryQueries)
    {
        _readLibraryQueries = readLibraryQueries;
    }

    public PagedActiveLoansReadModel ActiveLoans { get; private set; } =
        new([], 0, 1, 10, 0);

    public IReadOnlyList<PatronOptionReadModel> PatronOptions { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 10;

    [BindProperty(SupportsGet = true)]
    public int? PatronId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? BookTitleContains { get; set; }

    public int PreviousPageNumber => Math.Max(1, ActiveLoans.PageNumber - 1);
    public int NextPageNumber => ActiveLoans.PageNumber + 1;
    public bool HasPreviousPage => ActiveLoans.PageNumber > 1;
    public bool HasNextPage => ActiveLoans.PageNumber < ActiveLoans.TotalPages;

    public async Task OnGetAsync()
    {
        PatronOptions = await _readLibraryQueries.GetPatronOptionsAsync();

        ActiveLoans = await _readLibraryQueries.GetActiveLoansAsync(
            new ActiveLoansQuery(PageNumber, PageSize, PatronId, BookTitleContains));

        PageNumber = ActiveLoans.PageNumber;
        PageSize = ActiveLoans.PageSize;
    }
}
