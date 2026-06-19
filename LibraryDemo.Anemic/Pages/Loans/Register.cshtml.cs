using System.ComponentModel.DataAnnotations;
using LibraryDemo.Anemic.Services;
using LibraryDemo.Anemic.Services.ReadModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.Anemic.Pages.Loans;

public class RegisterModel : PageModel
{
    private readonly LoanService _loanService;
    private readonly LibraryReadService _libraryReadService;

    public RegisterModel(LoanService loanService, LibraryReadService libraryReadService)
    {
        _loanService = loanService;
        _libraryReadService = libraryReadService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public RegisterLoanResult? Result { get; private set; }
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
            var loan = await _loanService.BorrowBookAsync(Input.PatronId, Input.BookTitle);
            Result = new RegisterLoanResult(loan.Id, loan.DueDate);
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
        var patrons = await _libraryReadService.GetPatronOptionsAsync();
        PatronOptions = patrons
            .Select(p => new SelectListItem($"{p.Name} ({p.Email})", p.PatronId.ToString()))
            .ToList();
    }

    public record RegisterLoanResult(int LoanId, DateTime DueDate);
}
