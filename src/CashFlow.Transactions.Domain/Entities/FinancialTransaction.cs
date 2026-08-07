using CashFlow.Transactions.Domain.Enums;
using CashFlow.Transactions.Domain.Exceptions;

namespace CashFlow.Transactions.Domain.Entities;

public sealed class FinancialTransaction
{
    public const int MaxDescriptionLength = 200;

    private FinancialTransaction(
        Guid id,
        decimal amount,
        TransactionType type,
        DateTimeOffset occurredAt,
        string? description)
    {
        Id = id;
        Amount = amount;
        Type = type;
        OccurredAt = occurredAt;
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; }

    public decimal Amount { get; }

    public TransactionType Type { get; }

    public DateTimeOffset OccurredAt { get; }

    public string? Description { get; }

    public DateTimeOffset CreatedAt { get; }

    public static FinancialTransaction Create(
        decimal amount,
        TransactionType type,
        DateTimeOffset occurredAt,
        string? description)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("Transaction type is invalid.");
        }
        if (amount <= 0)
        {
            throw new DomainException(
                "Transaction amount must be greater than zero.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new DomainException(
                "Transaction amount cannot have more than two decimal places.");
        }

        if (occurredAt == default)
        {
            throw new DomainException(
                "Transaction occurrence date is required.");
        }

        var normalizedDescription = description?.Trim();

        if (normalizedDescription?.Length > MaxDescriptionLength)
        {
            throw new DomainException(
                $"Transaction description cannot exceed {MaxDescriptionLength} characters.");
        }

        return new FinancialTransaction(
            Guid.NewGuid(),
            amount,
            type,
            occurredAt,
            normalizedDescription);
    }
}