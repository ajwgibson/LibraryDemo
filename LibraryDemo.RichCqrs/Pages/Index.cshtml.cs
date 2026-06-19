using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LibraryDemo.RichCqrs.Queries;
using LibraryDemo.RichCqrs.Queries.ReadModels;

namespace LibraryDemo.RichCqrs.Pages;

public class IndexModel : PageModel
{
    private readonly IReadLibraryQueries _readLibraryQueries;

    public IndexModel(IReadLibraryQueries readLibraryQueries)
    {
        _readLibraryQueries = readLibraryQueries;
    }

    public LibraryDashboardReadModel Dashboard { get; private set; } = new(0, 0, 0);

    public async Task OnGetAsync()
    {
        Dashboard = await _readLibraryQueries.GetDashboardAsync();
    }
}
