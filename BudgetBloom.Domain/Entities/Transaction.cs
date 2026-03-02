namespace BudgetBloom.Domain.Entities;

public class Transaction
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Amount { get; set; }
    public int DayOfMonth { get; set; }
    public int OrganizationId { get; set; }
    public Organization Organization { get; set; }
    public List<Category> Categories { get; set; } = new List<Category>();
}
