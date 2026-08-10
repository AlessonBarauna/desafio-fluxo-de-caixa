namespace CashFlow.Transactions.Infrastructure.Persistence.Models;

public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    private OutboxMessage(
        Guid id,
        string type,
        string payload)
    {
        Id = id;
        Type = type;
        Payload = payload;
        OccurredOnUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOnUtc { get; private set; }

    public DateTimeOffset? ProcessedOnUtc { get; private set; }

    public string? Error { get; private set; }

    public int RetryCount { get; private set; }

    public static OutboxMessage Create(
        Guid id,
        string type,
        string payload)
    {
        return new OutboxMessage(id, type, payload);
    }

    public void MarkAsProcessed()
    {
        ProcessedOnUtc = DateTimeOffset.UtcNow;
        Error = null;
    }

    public void RegisterFailure(string error)
    {
        RetryCount++;
        Error = error;
    }
}