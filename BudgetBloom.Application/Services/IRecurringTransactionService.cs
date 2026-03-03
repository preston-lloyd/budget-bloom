using BudgetBloom.Application.Models;
using BudgetBloom.Domain.Entities;

namespace BudgetBloom.Application.Services;

public interface IRecurringTransactionService
{
    Task<PagedResult<RecurringTransaction>> GetListAsync(int organizationId, RecurringTransactionListQuery query);
    Task<RecurringTransaction?> GetAsync(int organizationId, int recurringTransactionId);
    Task<RecurringTransaction> CreateAsync(RecurringTransaction recurringTransaction);
    Task<RecurringTransaction> UpdateAsync(RecurringTransaction recurringTransaction);
    Task<RecurringTransaction> DeleteAsync(int organizationId, int recurringTransactionId);
}
