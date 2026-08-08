using CashFlow.Consolidation.Application.Abstractions;
using CashFlow.Consolidation.Domain.Entities;
using CashFlow.Consolidation.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Consolidation.Infrastructure.Persistence.Repositories;

public sealed class ConsolidationRepository(
    ConsolidationDbContext dbContext)
    : IConsolidationRepository
{
    public Task<DailyBalance?> GetByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return dbContext.DailyBalances.SingleOrDefaultAsync(
            dailyBalance => dailyBalance.Date == date,
            cancellationToken);
    }

    public Task<bool> HasProcessedTransactionAsync(
        Guid transactionId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.ProcessedTransactions.AnyAsync(
            item => item.TransactionId == transactionId,
            cancellationToken);
    }

    public void AddDailyBalance(DailyBalance dailyBalance)
    {
        dbContext.DailyBalances.Add(dailyBalance);
    }

    public void MarkTransactionAsProcessed(Guid transactionId)
    {
        var processedTransaction = new ProcessedTransaction(
            transactionId);

        dbContext.ProcessedTransactions.Add(processedTransaction);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}