namespace BudgetBloom.Domain.Entities;

public abstract class TransactionBase
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public string Notes { get; set; } = string.Empty;
    public int OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public int SourceId { get; set; }
    public Source Source { get; set; } = null!;
    public List<Category> Categories { get; set; } = new List<Category>();
}