namespace CashFlow.IntegrationEvents.Transactions;

public sealed record TransactionCreatedIntegrationEvent(
    Guid EventId,
    Guid TransactionId,
    decimal Amount,
    IntegrationTransactionType Type,
    DateTimeOffset OccurredAt,
    string? Description);