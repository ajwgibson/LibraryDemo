namespace LibraryDemo.RichCqrs.Queries.ReadModels;

public record PagedPatronsReadModel(
    IReadOnlyList<PatronReadModel> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);
