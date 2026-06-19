using LibraryDemo.Anemic.Services;
using LibraryDemo.Anemic.Services.ReadModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.Anemic.Pages;

public class ActiveLoansModel : PageModel
{
    private readonly LibraryReadService _libraryReadService;

    public ActiveLoansModel(LibraryReadService libraryReadService)
    {
        _libraryReadService = libraryReadService;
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
        PatronOptions = await _libraryReadService.GetPatronOptionsAsync();

        ActiveLoans = await _libraryReadService.GetActiveLoansAsync(
            PageNumber,
            PageSize,
            PatronId,
            BookTitleContains);

        PageNumber = ActiveLoans.PageNumber;
        PageSize = ActiveLoans.PageSize;
    }
}
