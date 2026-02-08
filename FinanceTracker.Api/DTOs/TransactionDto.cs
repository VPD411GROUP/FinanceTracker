using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Api.DTOs;

public class TransactionDto
{
    public int Id { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }

    public string FormattedAmount => Type == TransactionType.Income
        ? $"+{Amount:C}"
        : $"-{Amount:C}";
}