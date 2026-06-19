namespace LibraryDemo.Anemic.Services.ReadModels;

public record LibraryDashboardReadModel(int PatronCount, int ActiveLoanCount, int OverdueLoanCount);
