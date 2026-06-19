namespace LibraryDemo.Anemic.Models;

public class Patron
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
