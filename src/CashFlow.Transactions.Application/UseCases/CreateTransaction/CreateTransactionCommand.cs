using CashFlow.Transactions.Domain.Enums;

namespace CashFlow.Transactions.Application.UseCases.CreateTransaction;

public sealed record CreateTransactionCommand(
    decimal Amount,
    TransactionType Type,
    DateTimeOffset OccurredAt,
    string? Description);