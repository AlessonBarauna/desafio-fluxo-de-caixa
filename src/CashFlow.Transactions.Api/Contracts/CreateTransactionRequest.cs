using CashFlow.Transactions.Domain.Enums;

namespace CashFlow.Transactions.Api.Contracts;

public sealed record CreateTransactionRequest(
    decimal Amount,
    TransactionType Type,
    DateTimeOffset OccurredAt,
    string? Description);