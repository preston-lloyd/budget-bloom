namespace BudgetBloom.Domain.Entities;

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<User> Users { get; set; } = new List<User>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    public List<Source> Sources { get; set; } = new List<Source>();
}