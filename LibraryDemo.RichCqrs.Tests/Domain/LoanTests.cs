// =============================================================================
// Rule 3 Tests: A loan can only be extended a maximum of 2 times.
//
// RICH/DDD style: the rule lives inside Loan.Extend(), a pure method on a plain
// C# object.  No database, no context, no async – just:
//   1. Create a Patron (no infrastructure).
//   2. Call BorrowBook() to get a Loan.
//   3. Call Extend() and assert.
// The business rule is testable in complete isolation from all infrastructure.
// =============================================================================

using LibraryDemo.RichCqrs.Domain;

namespace LibraryDemo.RichCqrs.Tests.Domain;

public class LoanTests
{
    // ── helper ───────────────────────────────────────────────────────────────

    /// Returns a fresh active Loan via the domain, with zero infrastructure.
    private static Loan CreateActiveLoan()
    {
        var patron = new Patron("Alice", "alice@example.com");
        return patron.BorrowBook("Clean Code");
    }

    // ── tests ────────────────────────────────────────────────────────────────

    [Fact]
    public void Extend_FirstExtension_SucceedsAndIncrementsRenewalCount()
    {
        // Arrange
        var loan = CreateActiveLoan();

        // Act
        loan.Extend();

        // Assert
        Assert.Equal(1, loan.RenewalCount);
    }

    [Fact]
    public void Extend_FirstExtension_PushesOutDueDate()
    {
        // Arrange
        var loan = CreateActiveLoan();
        var originalDueDate = loan.DueDate;

        // Act
        loan.Extend();

        // Assert
        Assert.True(loan.DueDate > originalDueDate);
    }

    [Fact]
    public void Extend_SecondExtension_SucceedsAndIncrementsRenewalCount()
    {
        // Arrange
        var loan = CreateActiveLoan();
        loan.Extend(); // first

        // Act
        loan.Extend(); // second

        // Assert
        Assert.Equal(2, loan.RenewalCount);
    }

    [Fact]
    public void Extend_ThirdExtension_ThrowsInvalidOperationException()
    {
        // Arrange – exhaust both allowed renewals
        var loan = CreateActiveLoan();
        loan.Extend();
        loan.Extend();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => loan.Extend());
        Assert.Contains("maximum renewals", ex.Message);
    }

    [Fact]
    public void Extend_ThirdExtension_DoesNotMutateDueDate()
    {
        // Arrange
        var loan = CreateActiveLoan();
        loan.Extend();
        loan.Extend();
        var dueDateAfterTwoExtensions = loan.DueDate;

        // Act – swallow the expected exception
        Assert.Throws<InvalidOperationException>(() => loan.Extend());

        // Assert – entity remains in its last valid state
        Assert.Equal(dueDateAfterTwoExtensions, loan.DueDate);
    }
}
