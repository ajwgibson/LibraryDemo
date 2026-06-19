using LibraryDemo.RichCqrs.Features.Setup;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.RichCqrs.Pages.Admin;

public class SeedModel : PageModel
{
    private readonly SeedDemoDataCommandHandler _handler;

    public SeedModel(SeedDemoDataCommandHandler handler)
    {
        _handler = handler;
    }

    public SeedDemoDataResult? Result { get; private set; }

    public void OnGet()
    {
    }

    public async Task OnPostAsync()
    {
        Result = await _handler.HandleAsync(new SeedDemoDataCommand());
    }
}
