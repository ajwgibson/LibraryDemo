using LibraryDemo.RichCqrs.Queries.ReadModels;

namespace LibraryDemo.RichCqrs.Queries;

public interface IReadLibraryQueries
{
    Task<LibraryDashboardReadModel> GetDashboardAsync();
    Task<PagedActiveLoansReadModel> GetActiveLoansAsync(ActiveLoansQuery query);
    Task<PagedPatronsReadModel> GetPatronsAsync(PatronsQuery query);
    Task<IReadOnlyList<PatronOptionReadModel>> GetPatronOptionsAsync();
    Task<PagedOverdueLoansReadModel> GetOverdueLoansAsync(OverdueLoansQuery query);
}
