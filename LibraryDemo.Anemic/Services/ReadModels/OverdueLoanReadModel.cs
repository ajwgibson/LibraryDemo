namespace LibraryDemo.Anemic.Services.ReadModels;

public record OverdueLoanReadModel(
    int LoanId,
    int PatronId,
    string PatronName,
    string BookTitle,
    DateTime DueDate,
    int DaysOverdue,
    int RenewalCount,
    bool CanExtend,
    string? CannotExtendReason);
