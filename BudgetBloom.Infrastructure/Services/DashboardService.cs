using BudgetBloom.Application.Services;
using BudgetBloom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BudgetBloom.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _dbContext;

    public DashboardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<decimal> GetCurrentBalance(int organizationId)
    {
        return await _dbContext.Transactions
            .Where(t => t.OrganizationId == organizationId)
            .SumAsync(t => t.Amount);
    }

    public async Task<decimal> GetTotalRecurringIncome(int organizationId)
    {
        return await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Expense)
            .SumAsync(rt => rt.Amount);
    }

    public async Task<decimal> GetTotalRecurringExpenses(int organizationId)
    {
        return await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Income)
            .SumAsync(rt => rt.Amount);
    }

    public async Task<decimal> GetTimeframeRecurringIncome(int organizationId, int startDay, int endDay)
    {
        return await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Income)
            .Where(rt => rt.DayOfMonth >= startDay && rt.DayOfMonth <= endDay)
            .SumAsync(rt => rt.Amount);
    }

    public async Task<decimal> GetTimeframeRecurringExpenses(int organizationId, int startDay, int endDay)
    {
        return await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Type == TransactionType.Expense)
            .Where(rt => rt.DayOfMonth >= startDay && rt.DayOfMonth <= endDay)
            .SumAsync(rt => rt.Amount);
    }

    public async Task<decimal> GetTimeframeRecurringBalance(int organizationId, int startDay, int endDay)
    {
        var currentBalance = await GetCurrentBalance(organizationId);
        var income = await GetTimeframeRecurringIncome(organizationId, startDay, endDay);
        var expenses = await GetTimeframeRecurringExpenses(organizationId, startDay, endDay);
        return currentBalance + income - expenses;
    }
}
