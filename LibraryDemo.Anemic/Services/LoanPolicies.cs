namespace LibraryDemo.Anemic.Services;

public static class LoanPolicies
{
    public const int MaxActiveLoans = 5;
    public const int MaxRenewals = 2;
    public const int LoanPeriodDays = 14;

    private const string ReturnedLoanCannotBeExtendedMessage =
        "Cannot extend a loan that has already been returned.";

    public readonly record struct LoanExtensionPolicy(bool CanExtend, string? Reason);

    public static LoanExtensionPolicy EvaluateExtension(bool isActive, int renewalCount)
    {
        if (!isActive)
            return new LoanExtensionPolicy(false, ReturnedLoanCannotBeExtendedMessage);

        if (renewalCount >= MaxRenewals)
            return new LoanExtensionPolicy(
                false,
                $"Loan cannot be extended: maximum renewals ({MaxRenewals}) already reached.");

        return new LoanExtensionPolicy(true, null);
    }
}
