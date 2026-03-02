namespace BudgetBloom.Domain.Entities;

public class Source
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int OrganizationId { get; set; }
    public Organization Organization { get; set; }
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
}