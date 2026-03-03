namespace BudgetBloom.Domain.Entities;

public enum TransactionType
{
    Income = 0,
    Expense = 1,
    Transfer = 2
}

public class Transaction : TransactionBase
{
    public DateTime Date { get; set; }
}
