using System.ComponentModel.DataAnnotations;
using LibraryDemo.RichCqrs.Features.Loans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.RichCqrs.Pages.Loans;

public class ExtendModel : PageModel
{
    private readonly ExtendLoanCommandHandler _handler;

    public ExtendModel(ExtendLoanCommandHandler handler)
    {
        _handler = handler;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public int? LoanId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ReturnTo { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ReturnPageNumber { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ReturnPageSize { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ReturnPatronId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ReturnBookTitleContains { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public ExtendLoanResult? Result { get; private set; }

    public class InputModel
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int LoanId { get; set; }
    }

    public void OnGet()
    {
        if (LoanId is > 0)
        {
            Input.LoanId = LoanId.Value;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            Result = await _handler.HandleAsync(new ExtendLoanCommand(Input.LoanId));

            if (IsSupportedReturnPage(ReturnTo))
            {
                StatusMessage = $"Loan {Result.LoanId} extended. New due date (UTC): {Result.NewDueDate:yyyy-MM-dd}.";

                return RedirectToPage(
                    ReturnTo,
                    new
                    {
                        PageNumber = ReturnPageNumber,
                        PageSize = ReturnPageSize,
                        PatronId = ReturnPatronId,
                        BookTitleContains = ReturnBookTitleContains
                    });
            }

            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }

    private static bool IsSupportedReturnPage(string? page) =>
        page is "/ActiveLoans" or "/Overdue";
}
