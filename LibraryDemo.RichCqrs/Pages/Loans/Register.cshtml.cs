using System.ComponentModel.DataAnnotations;
using LibraryDemo.RichCqrs.Features.Loans;
using LibraryDemo.RichCqrs.Queries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.RichCqrs.Pages.Loans;

public class RegisterModel : PageModel
{
    private readonly BorrowBookCommandHandler _handler;
    private readonly IReadLibraryQueries _readLibraryQueries;

    public RegisterModel(BorrowBookCommandHandler handler, IReadLibraryQueries readLibraryQueries)
    {
        _handler = handler;
        _readLibraryQueries = readLibraryQueries;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public BorrowBookResult? Result { get; private set; }
    public IReadOnlyList<SelectListItem> PatronOptions { get; private set; } = [];

    public class InputModel
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int PatronId { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string BookTitle { get; set; } = string.Empty;
    }

    public async Task OnGetAsync()
    {
        await LoadPatronOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPatronOptionsAsync();

        if (!ModelState.IsValid)
            return Page();

        try
        {
            Result = await _handler.HandleAsync(new BorrowBookCommand(Input.PatronId, Input.BookTitle));
            ModelState.Clear();
            Input = new InputModel();
            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }

    private async Task LoadPatronOptionsAsync()
    {
        var patrons = await _readLibraryQueries.GetPatronOptionsAsync();
        PatronOptions = patrons
            .Select(p => new SelectListItem($"{p.Name} ({p.Email})", p.PatronId.ToString()))
            .ToList();
    }
}
