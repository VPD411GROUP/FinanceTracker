using AutoMapper;
using FinanceTracker.Api.DTOs;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Infrastructure.Repositories.Interfaces;
using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Services;

public class FinanceService : IFinanceService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public FinanceService(ITransactionRepository tRepository,
        ICategoryRepository cRepository,
        IMapper mapper)
    {
        _transactionRepository = tRepository;
        _categoryRepository = cRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
    }

    public async Task<TransactionDto?> GetTransactionByIdAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        return transaction == null ? null : _mapper.Map<TransactionDto>(transaction);
    }

    public async Task<TransactionDto> AddTransactionAsync(CreateTransactionDto createDto)
    {
        var transaction = new Transaction
        {
            Description = createDto.Description,
            Amount = createDto.Amount,
            Type = createDto.Type,
            CategoryId = createDto.CategoryId,
        };

        var created = await _transactionRepository.AddAsync(transaction);
        return _mapper.Map<TransactionDto>(created);
    }

    public async Task<TransactionDto> UpdateTransactionAsync(int id, UpdateTransactionDto updateDto)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction is null)
            return null;

        transaction.Description = updateDto.Description;
        transaction.Amount = updateDto.Amount;
        transaction.Type = updateDto.Type;
        transaction.CategoryId = updateDto.CategoryId;

        await _transactionRepository.UpdateAsync(transaction);
        return _mapper.Map<TransactionDto>(transaction);
    }

    public async Task<bool> DeleteTransactionAsync(int id)
    {
        var transactionn = await _transactionRepository.GetByIdAsync(id);
        if(transactionn is null) return false;
        await _transactionRepository.DeleteAsync(transactionn);
        return true;
    }

    public async Task<IEnumerable<Category>> GetCategoriesByTypeAsync(TransactionType? type = null)
    {
        if (type.HasValue)
            return await _categoryRepository.GetByTypeAsync(type.Value);

        return await _categoryRepository.GetAllAsync();
    }
}
