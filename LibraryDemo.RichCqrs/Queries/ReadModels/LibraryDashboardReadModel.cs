namespace LibraryDemo.RichCqrs.Queries.ReadModels;

public record LibraryDashboardReadModel(int PatronCount, int ActiveLoanCount, int OverdueLoanCount);
