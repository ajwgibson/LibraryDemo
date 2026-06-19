using LibraryDemo.Anemic.Services;
using LibraryDemo.Anemic.Services.ReadModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.Anemic.Pages;

public class PatronsModel : PageModel
{
    private readonly LibraryReadService _libraryReadService;

    public PatronsModel(LibraryReadService libraryReadService)
    {
        _libraryReadService = libraryReadService;
    }

    public PagedPatronsReadModel Patrons { get; private set; } =
        new([], 0, 1, 10, 0);

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 10;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public int PreviousPageNumber => Math.Max(1, Patrons.PageNumber - 1);
    public int NextPageNumber => Patrons.PageNumber + 1;
    public bool HasPreviousPage => Patrons.PageNumber > 1;
    public bool HasNextPage => Patrons.PageNumber < Patrons.TotalPages;

    public async Task OnGetAsync()
    {
        Patrons = await _libraryReadService.GetPatronsAsync(PageNumber, PageSize, Search);

        PageNumber = Patrons.PageNumber;
        PageSize = Patrons.PageSize;
    }
}
