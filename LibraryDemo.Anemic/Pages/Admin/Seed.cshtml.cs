using LibraryDemo.Anemic.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.Anemic.Pages.Admin;

public class SeedModel : PageModel
{
    private readonly DemoDataService _demoDataService;

    public SeedModel(DemoDataService demoDataService)
    {
        _demoDataService = demoDataService;
    }

    public SeedDemoDataResult? Result { get; private set; }

    public void OnGet()
    {
    }

    public async Task OnPostAsync()
    {
        Result = await _demoDataService.SeedAsync();
    }
}
