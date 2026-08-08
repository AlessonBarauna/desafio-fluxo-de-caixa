using CashFlow.Consolidation.Domain.Enums;

namespace CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;

public sealed record ConsolidateTransactionCommand(
    Guid TransactionId,
    decimal Amount,
    TransactionType Type,
    DateTimeOffset OccurredAt);