using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Api.DTOs;

public class CreateTransactionDto
{
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type {  get; set; }
    public int CategoryId { get; set; }
}
