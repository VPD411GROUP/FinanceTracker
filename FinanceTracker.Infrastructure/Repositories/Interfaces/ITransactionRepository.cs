using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Infrastructure.Repositories.Interfaces;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetByTypeAsync(TransactionType type);
    Task<IEnumerable<Transaction>> GetByCategoryAsync(int categoryId);
    // Task<decimal> GetTotalIncomeAsync();
    // Task<decimal> GetTotalExpensesAsync();
}