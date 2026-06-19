namespace LibraryDemo.RichCqrs.Domain;

public class Loan
{
    private const int ExtensionDays = 14;

    // EF Core reconstruction constructor
    protected Loan() { }

    internal Loan(int patronId, string bookTitle, DateTime borrowedDate, DateTime dueDate)
    {
        PatronId = patronId;
        BookTitle = bookTitle;
        BorrowedDate = borrowedDate;
        DueDate = dueDate;
        RenewalCount = 0;
    }

    public int Id { get; private set; }
    public int PatronId { get; private set; }
    public string BookTitle { get; private set; } = string.Empty;
    public DateTime BorrowedDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? ReturnedDate { get; private set; }
    public int RenewalCount { get; private set; }

    public bool IsActive => ReturnedDate == null;
    public bool IsOverdue => IsActive && DueDate < DateTime.UtcNow;

    public void Extend()
    {
        LoanRules.EnsureCanExtend(IsActive, RenewalCount);

        DueDate = DueDate.AddDays(ExtensionDays);
        RenewalCount++;
    }
}
