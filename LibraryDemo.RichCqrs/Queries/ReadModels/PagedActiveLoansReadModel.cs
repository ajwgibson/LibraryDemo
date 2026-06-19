namespace LibraryDemo.RichCqrs.Queries.ReadModels;

public record PagedActiveLoansReadModel(
    IReadOnlyList<ActiveLoanReadModel> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);
