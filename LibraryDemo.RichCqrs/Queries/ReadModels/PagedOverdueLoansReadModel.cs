namespace LibraryDemo.RichCqrs.Queries.ReadModels;

public record PagedOverdueLoansReadModel(
    IReadOnlyList<OverdueLoanReadModel> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);
