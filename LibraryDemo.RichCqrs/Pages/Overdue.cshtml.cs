using LibraryDemo.RichCqrs.Queries;
using LibraryDemo.RichCqrs.Queries.ReadModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.RichCqrs.Pages;

public class OverdueModel : PageModel
{
    private readonly IReadLibraryQueries _readLibraryQueries;

    public OverdueModel(IReadLibraryQueries readLibraryQueries)
    {
        _readLibraryQueries = readLibraryQueries;
    }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 10;

    [BindProperty(SupportsGet = true)]
    public int? PatronId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? BookTitleContains { get; set; }

    public PagedOverdueLoansReadModel OverdueLoans { get; private set; } =
        new([], 0, 1, 10, 0);

    public IReadOnlyList<PatronOptionReadModel> PatronOptions { get; private set; } = [];

    public int PreviousPageNumber => Math.Max(1, OverdueLoans.PageNumber - 1);
    public int NextPageNumber => OverdueLoans.PageNumber + 1;
    public bool HasPreviousPage => OverdueLoans.PageNumber > 1;
    public bool HasNextPage => OverdueLoans.PageNumber < OverdueLoans.TotalPages;

    public async Task OnGetAsync()
    {
        PatronOptions = await _readLibraryQueries.GetPatronOptionsAsync();

        OverdueLoans = await _readLibraryQueries.GetOverdueLoansAsync(
            new OverdueLoansQuery(PageNumber, PageSize, PatronId, BookTitleContains));

        PageNumber = OverdueLoans.PageNumber;
        PageSize = OverdueLoans.PageSize;
    }
}
