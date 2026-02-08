using FinanceTracker.Infrastructure.Repositories.Interfaces;
using FinanceTracker.Domain.Entities;
using FinanceTracker.Infrastucture.Context;
using Microsoft.EntityFrameworkCore;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Infrastructure.Repositories;

public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(FinanceDbContext context) : base(context) { }

    public override async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _dbSet
            .Include(t => t.Category)
            .OrderByDescending(t => t.Id)
            .ToListAsync();

    }

    public override async Task<Transaction?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Transaction>> GetByCategoryAsync(int categoryId)
    {
        return await _dbSet
            .Include(t => t.Category)
            .Where(t => t.CategoryId == categoryId)
            .OrderByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByTypeAsync(TransactionType type)
    {
        return await _dbSet
            .Include(t => t.Category)
            .Where(t => t.Type == type)
            .OrderByDescending(t => t.Id)
            .ToListAsync();
    }
}