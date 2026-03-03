namespace BudgetBloom.Domain.Entities;

public enum FrequencyType
{
    Daily = 0,
    Weekly = 1,
    Monthly = 2,
    Yearly = 3
}

public class RecurringTransaction : TransactionBase
{
    public int DayOfMonth { get; set; }
    public int Frequency { get; set; }
    public FrequencyType FrequencyType { get; set; } = FrequencyType.Monthly;
}