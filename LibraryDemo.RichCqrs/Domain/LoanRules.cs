namespace LibraryDemo.RichCqrs.Domain;

public static class LoanRules
{
    public const int MaxRenewals = 2;

    private const string ReturnedLoanCannotBeExtendedMessage =
        "Cannot extend a loan that has already been returned.";

    public readonly record struct LoanExtensionRuleResult(bool CanExtend, string? Reason);

    public static LoanExtensionRuleResult EvaluateExtension(bool isActive, int renewalCount)
    {
        if (!isActive)
            return new LoanExtensionRuleResult(false, ReturnedLoanCannotBeExtendedMessage);

        if (renewalCount >= MaxRenewals)
            return new LoanExtensionRuleResult(
                false,
                $"Loan cannot be extended: maximum renewals ({MaxRenewals}) already reached.");

        return new LoanExtensionRuleResult(true, null);
    }

    public static bool CanExtend(int renewalCount) => EvaluateExtension(isActive: true, renewalCount).CanExtend;

    public static string? GetCannotExtendReason(int renewalCount) =>
        EvaluateExtension(isActive: true, renewalCount).Reason;

    public static void EnsureCanExtend(bool isActive, int renewalCount)
    {
        var result = EvaluateExtension(isActive, renewalCount);
        if (!result.CanExtend)
            throw new InvalidOperationException(result.Reason ?? "Loan cannot be extended.");
    }
}
