namespace BudgetBloom.Application.Services;

public class DashboardService
{
    private readonly AppDbContext _dbContext;

    public DashboardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<decimal> GetCurrentBalance(int organizationId)
    {
        var currentBalance = await _dbContext.Transactions
            .Where(t => t.OrganizationId == organizationId)
            .SumAsync(t => t.Amount);

        return currentBalance;
    }

    public async Task<decimal> GetTotalRecurringIncome(int organizationId)
    {
        var recurringExpenses = await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Expense)
            .SumAsync(rt => rt.Amount);

        return recurringExpenses;
    }

    public async Task<decimal> GetTotalRecurringExpenses(int organizationId)
    {
        var recurringIncome = await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Income)
            .SumAsync(rt => rt.Amount);

        return recurringIncome;
    }

    public async Task<decimal> GetTimeframeRecurringIncome(int organizationId, int startDay, int endDay)
    {
        var recurringIncome = await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Income)
            .Where(rt => rt.DayOfMonth >= startDay && rt.DayOfMonth <= endDay)
            .SumAsync(rt => rt.Amount);

        return recurringIncome;
    }

    public async Task<decimal> GetTimeframeRecurringExpenses(int organizationId, int startDay, int endDay)
    {
        var recurringExpenses = await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Expense)
            .Where(rt => rt.DayOfMonth >= startDay && rt.DayOfMonth <= endDay)
            .SumAsync(rt => rt.Amount);

        return recurringExpenses;
    }

    public async Task<decimal> GetTimeframeRecurringBalance(int organizationId, int startDay, int endDay)
    {
        var currentBalance = await GetCurrentBalance(organizationId);
        var income = await GetTimeframeRecurringIncome(organizationId, startDay, endDay);
        var expenses = await GetTimeframeRecurringExpenses(organizationId, startDay, endDay);
        return currentBalance + income - expenses;
    }
}