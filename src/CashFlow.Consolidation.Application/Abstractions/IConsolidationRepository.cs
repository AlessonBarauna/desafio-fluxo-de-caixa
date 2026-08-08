using CashFlow.Consolidation.Domain.Entities;

namespace CashFlow.Consolidation.Application.Abstractions;

public interface IConsolidationRepository
{
    Task<DailyBalance?> GetByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<bool> HasProcessedTransactionAsync(
        Guid transactionId,
        CancellationToken cancellationToken = default);

    void AddDailyBalance(DailyBalance dailyBalance);

    void MarkTransactionAsProcessed(Guid transactionId);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}