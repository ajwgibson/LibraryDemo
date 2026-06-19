namespace LibraryDemo.RichCqrs.Queries.ReadModels;

public record PatronReadModel(
    int PatronId,
    string Name,
    string Email,
    int ActiveLoanCount,
    int OverdueLoanCount);
