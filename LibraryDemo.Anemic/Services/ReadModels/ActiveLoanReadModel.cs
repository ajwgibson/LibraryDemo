namespace LibraryDemo.Anemic.Services.ReadModels;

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
