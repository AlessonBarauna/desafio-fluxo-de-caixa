using CashFlow.Transactions.Domain.Enums;

namespace CashFlow.Transactions.Application.UseCases.CreateTransaction;

public sealed record CreateTransactionResult(
    Guid Id,
    decimal Amount,
    TransactionType Type,
    DateTimeOffset OccurredAt,
    string? Description,
    DateTimeOffset CreatedAt);