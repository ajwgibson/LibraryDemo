using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LibraryDemo.Anemic.Services;
using LibraryDemo.Anemic.Services.ReadModels;

namespace LibraryDemo.Anemic.Pages;

public class IndexModel : PageModel
{
    private readonly LibraryReadService _libraryReadService;

    public IndexModel(LibraryReadService libraryReadService)
    {
        _libraryReadService = libraryReadService;
    }

    public LibraryDashboardReadModel Dashboard { get; private set; } = new(0, 0, 0);

    public async Task OnGetAsync()
    {
        Dashboard = await _libraryReadService.GetDashboardAsync();
    }
}
