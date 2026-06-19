namespace LibraryDemo.RichCqrs.Domain;

public class Patron
{
    private const int MaxActiveLoans = 5;
    private const int LoanPeriodDays = 14;

    private readonly List<Loan> _loans = new();

    // EF Core reconstruction constructor
    protected Patron() { }

    public Patron(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public IReadOnlyCollection<Loan> Loans => _loans.AsReadOnly();

    public Loan BorrowBook(string bookTitle)
    {
        var activeLoans = _loans.Where(l => l.IsActive).ToList();

        if (activeLoans.Count >= MaxActiveLoans)
            throw new InvalidOperationException(
                $"Patron cannot borrow: already has {activeLoans.Count} active loans (limit is {MaxActiveLoans}).");

        if (activeLoans.Any(l => l.IsOverdue))
            throw new InvalidOperationException(
                "Patron cannot borrow: one or more active loans are overdue.");

        var now = DateTime.UtcNow;
        var loan = new Loan(Id, bookTitle, now, now.AddDays(LoanPeriodDays));
        _loans.Add(loan);
        return loan;
    }

    internal Loan SeedLoan(string bookTitle, DateTime borrowedDateUtc, DateTime dueDateUtc)
    {
        if (string.IsNullOrWhiteSpace(bookTitle))
            throw new ArgumentException("Book title is required.", nameof(bookTitle));

        if (dueDateUtc <= borrowedDateUtc)
            throw new ArgumentException("Due date must be after borrowed date.", nameof(dueDateUtc));

        var activeLoanCount = _loans.Count(l => l.IsActive);
        if (activeLoanCount >= MaxActiveLoans)
            throw new InvalidOperationException(
                $"Patron cannot have more than {MaxActiveLoans} active loans.");

        var loan = new Loan(Id, bookTitle, borrowedDateUtc, dueDateUtc);
        _loans.Add(loan);
        return loan;
    }
}
