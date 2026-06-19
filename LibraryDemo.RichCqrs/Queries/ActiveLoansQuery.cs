namespace LibraryDemo.RichCqrs.Queries;

public record ActiveLoansQuery(
    int PageNumber = 1,
    int PageSize = 10,
    int? PatronId = null,
    string? BookTitleContains = null);
