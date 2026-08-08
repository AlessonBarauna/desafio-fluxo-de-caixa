namespace CashFlow.Consolidation.Infrastructure.Persistence.Models;

public sealed class ProcessedTransaction
{
    private ProcessedTransaction()
    {
    }

    public ProcessedTransaction(Guid transactionId)
    {
        TransactionId = transactionId;
        ProcessedAt = DateTimeOffset.UtcNow;
    }

    public Guid TransactionId { get; private set; }

    public DateTimeOffset ProcessedAt { get; private set; }
}