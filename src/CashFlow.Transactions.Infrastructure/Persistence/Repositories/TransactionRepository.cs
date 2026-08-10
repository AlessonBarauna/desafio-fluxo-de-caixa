using System.Text.Json;
using CashFlow.IntegrationEvents.Transactions;
using CashFlow.Transactions.Application.Abstractions;
using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Infrastructure.Persistence.Models;

namespace CashFlow.Transactions.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository(
    TransactionsDbContext dbContext)
    : ITransactionRepository
{
    public async Task AddAsync(
        FinancialTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        var integrationEvent = CreateIntegrationEvent(transaction);

        var outboxMessage = OutboxMessage.Create(
            integrationEvent.EventId,
            nameof(TransactionCreatedIntegrationEvent),
            JsonSerializer.Serialize(integrationEvent));

        await dbContext.Transactions.AddAsync(
            transaction,
            cancellationToken);

        await dbContext.OutboxMessages.AddAsync(
            outboxMessage,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static TransactionCreatedIntegrationEvent CreateIntegrationEvent(
        FinancialTransaction transaction)
    {
        var integrationType = transaction.Type switch
        {
            Domain.Enums.TransactionType.Credit =>
                IntegrationTransactionType.Credit,

            Domain.Enums.TransactionType.Debit =>
                IntegrationTransactionType.Debit,

            _ => throw new InvalidOperationException(
                "Unsupported transaction type.")
        };

        return new TransactionCreatedIntegrationEvent(
            Guid.NewGuid(),
            transaction.Id,
            transaction.Amount,
            integrationType,
            transaction.OccurredAt,
            transaction.Description);
    }
}