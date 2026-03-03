using BudgetBloom.Domain.Entities;

namespace BudgetBloom.Application.Models;

public class RecurringTransactionListQuery
{
    public string? Name { get; set; }
    public TransactionType? Type { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
