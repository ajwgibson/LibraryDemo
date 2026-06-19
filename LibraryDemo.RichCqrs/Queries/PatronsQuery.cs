namespace LibraryDemo.RichCqrs.Queries;

public record PatronsQuery(
	int PageNumber = 1,
	int PageSize = 10,
	string? Search = null);
