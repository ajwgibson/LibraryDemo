namespace LibraryDemo.Anemic.Models;

public class Loan
{
    public int Id { get; set; }
    public int PatronId { get; set; }
    public Patron Patron { get; set; } = null!;
    public string BookTitle { get; set; } = string.Empty;
    public DateTime BorrowedDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedDate { get; set; }
    public int RenewalCount { get; set; }
}
