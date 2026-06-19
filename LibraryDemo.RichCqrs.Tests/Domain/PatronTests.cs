using System.Reflection;
using LibraryDemo.RichCqrs.Domain;

namespace LibraryDemo.RichCqrs.Tests.Domain;

public class PatronTests
{
    [Fact]
    public void BorrowBook_WithValidState_CreatesActiveLoanWithExpectedDefaults()
    {
        var patron = new Patron("Alice", "alice@example.com");
        var before = DateTime.UtcNow;

        var loan = patron.BorrowBook("Clean Code");

        var after = DateTime.UtcNow;
        Assert.True(loan.IsActive);
        Assert.Equal(0, loan.RenewalCount);
        Assert.Equal("Clean Code", loan.BookTitle);
        Assert.InRange(loan.BorrowedDate, before, after);
        Assert.InRange(loan.DueDate, before.AddDays(14), after.AddDays(14));
        Assert.Single(patron.Loans);
    }

    [Fact]
    public void BorrowBook_WhenAtMaxActiveLoans_ThrowsInvalidOperationException()
    {
        var patron = new Patron("Alice", "alice@example.com");

        for (var i = 1; i <= 5; i++)
        {
            patron.BorrowBook($"Book {i}");
        }

        var ex = Assert.Throws<InvalidOperationException>(() => patron.BorrowBook("Book 6"));
        Assert.Contains("limit is 5", ex.Message);
    }

    [Fact]
    public void BorrowBook_WhenAnyActiveLoanIsOverdue_ThrowsInvalidOperationException()
    {
        var patron = new Patron("Alice", "alice@example.com");
        var overdueLoan = patron.BorrowBook("Overdue Book");
        SetDueDate(overdueLoan, DateTime.UtcNow.AddDays(-1));

        var ex = Assert.Throws<InvalidOperationException>(() => patron.BorrowBook("Another Book"));
        Assert.Contains("overdue", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static void SetDueDate(Loan loan, DateTime dueDate)
    {
        var dueDateProperty = typeof(Loan).GetProperty(nameof(Loan.DueDate), BindingFlags.Instance | BindingFlags.Public)
            ?? throw new InvalidOperationException("Loan.DueDate property not found.");

        dueDateProperty.SetValue(loan, dueDate);
    }
}