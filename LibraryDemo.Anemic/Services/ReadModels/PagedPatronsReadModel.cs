namespace LibraryDemo.Anemic.Services.ReadModels;

public record PagedPatronsReadModel(
    IReadOnlyList<PatronReadModel> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);
