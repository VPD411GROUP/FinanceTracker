using FinanceTracker.Api.DTOs;
using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Interfaces;

public interface IFinanceService
{
    Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync();
    Task<TransactionDto?> GetTransactionByIdAsync(int id);
    Task<TransactionDto> AddTransactionAsync(CreateTransactionDto createDto);
    Task<TransactionDto> UpdateTransactionAsync(int id, UpdateTransactionDto updateDto);
    Task<bool> DeleteTransactionAsync(int id);
    Task<IEnumerable<Category>> GetCategoriesByTypeAsync(TransactionType? type = null);
}
