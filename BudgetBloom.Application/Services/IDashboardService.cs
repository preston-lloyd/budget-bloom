namespace BudgetBloom.Application.Services;

public interface IDashboardService
{
    Task<decimal> GetCurrentBalance(int organizationId);
    Task<decimal> GetTotalRecurringIncome(int organizationId);
    Task<decimal> GetTotalRecurringExpenses(int organizationId);
    Task<decimal> GetTimeframeRecurringIncome(int organizationId, int startDay, int endDay);
    Task<decimal> GetTimeframeRecurringExpenses(int organizationId, int startDay, int endDay);
    Task<decimal> GetTimeframeRecurringBalance(int organizationId, int startDay, int endDay);
}
