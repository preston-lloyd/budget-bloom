using BudgetBloom.Application.Models;
using BudgetBloom.Application.Services;
using BudgetBloom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BudgetBloom.Infrastructure.Services;

public class RecurringTransactionService : IRecurringTransactionService
{
    private readonly AppDbContext _dbContext;

    public RecurringTransactionService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<RecurringTransaction>> GetListAsync(
        int organizationId,
        RecurringTransactionListQuery query)
    {
        var q = _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId);

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(rt => rt.Name.Contains(query.Name));

        if (query.Type is { } type)
            q = q.Where(rt => rt.Type == type);

        var totalCount = await q.CountAsync();

        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await q
            .OrderBy(rt => rt.DayOfMonth)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<RecurringTransaction>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<RecurringTransaction?> GetAsync(int organizationId, int recurringTransactionId)
    {
        return await _dbContext.RecurringTransactions
            .Where(rt => rt.OrganizationId == organizationId && rt.Id == recurringTransactionId)
            .FirstOrDefaultAsync();
    }

    public async Task<RecurringTransaction> CreateAsync(RecurringTransaction recurringTransaction)
    {
        _dbContext.RecurringTransactions.Add(recurringTransaction);
        await _dbContext.SaveChangesAsync();
        return recurringTransaction;
    }

    public async Task<RecurringTransaction> UpdateAsync(RecurringTransaction recurringTransaction)
    {
        _dbContext.RecurringTransactions.Update(recurringTransaction);
        await _dbContext.SaveChangesAsync();
        return recurringTransaction;
    }

    public async Task<RecurringTransaction> DeleteAsync(int organizationId, int recurringTransactionId)
    {
        var recurringTransaction = await GetAsync(organizationId, recurringTransactionId)
            ?? throw new InvalidOperationException($"Recurring transaction {recurringTransactionId} not found.");
        _dbContext.RecurringTransactions.Remove(recurringTransaction);
        await _dbContext.SaveChangesAsync();
        return recurringTransaction;
    }
}
