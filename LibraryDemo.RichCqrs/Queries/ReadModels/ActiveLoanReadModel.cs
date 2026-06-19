namespace LibraryDemo.RichCqrs.Queries.ReadModels;

public record ActiveLoanReadModel(
    int LoanId,
    int PatronId,
    string PatronName,
    string BookTitle,
    DateTime DueDate,
    bool IsOverdue,
    int RenewalCount,
    bool CanExtend,
    string? CannotExtendReason);
