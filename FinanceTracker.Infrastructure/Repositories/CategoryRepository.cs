using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;
using FinanceTracker.Infrastructure.Repositories.Interfaces;
using FinanceTracker.Infrastucture.Context;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Infrastructure.Repositories;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(FinanceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Category>> GetByTypeAsync(TransactionType type)
    {
        return await _dbSet
            .Where(c => c.Type == type)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
