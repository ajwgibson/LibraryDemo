using System.ComponentModel.DataAnnotations;
using LibraryDemo.Anemic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryDemo.Anemic.Pages.Loans;

public class ExtendModel : PageModel
{
    private readonly LoanService _loanService;

    public ExtendModel(LoanService loanService)
    {
        _loanService = loanService;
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
            var loan = await _loanService.ExtendLoanAsync(Input.LoanId);
            Result = new ExtendLoanResult(loan.Id, loan.DueDate, loan.RenewalCount);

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

    public record ExtendLoanResult(int LoanId, DateTime NewDueDate, int RenewalCount);
}
