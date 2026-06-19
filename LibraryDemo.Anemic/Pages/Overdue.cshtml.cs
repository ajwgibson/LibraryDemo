using LibraryDemo.Anemic.Services;
using LibraryDemo.Anemic.Services.ReadModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.Anemic.Pages;

public class OverdueModel : PageModel
{
    private readonly LibraryReadService _libraryReadService;

    public OverdueModel(LibraryReadService libraryReadService)
    {
        _libraryReadService = libraryReadService;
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
        PatronOptions = await _libraryReadService.GetPatronOptionsAsync();

        OverdueLoans = await _libraryReadService.GetOverdueLoansAsync(
            PageNumber,
            PageSize,
            PatronId,
            BookTitleContains);

        PageNumber = OverdueLoans.PageNumber;
        PageSize = OverdueLoans.PageSize;
    }
}
