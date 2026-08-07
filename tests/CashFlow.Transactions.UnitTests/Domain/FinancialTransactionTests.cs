using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Domain.Enums;
using CashFlow.Transactions.Domain.Exceptions;

namespace CashFlow.Transactions.UnitTests.Domain;

public sealed class FinancialTransactionTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateTransaction()
    {
        // Arrange
        const decimal amount = 150.50m;
        const string description = "Venda no cartão";
        var occurredAt = DateTimeOffset.UtcNow;

        // Act
        var transaction = FinancialTransaction.Create(
            amount,
            TransactionType.Credit,
            occurredAt,
            description);

        // Assert
        Assert.NotEqual(Guid.Empty, transaction.Id);
        Assert.Equal(amount, transaction.Amount);
        Assert.Equal(TransactionType.Credit, transaction.Type);
        Assert.Equal(occurredAt, transaction.OccurredAt);
        Assert.Equal(description, transaction.Description);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Create_WithNonPositiveAmount_ShouldThrowDomainException(
        decimal invalidAmount)
    {
        var action = () => FinancialTransaction.Create(
            invalidAmount,
            TransactionType.Debit,
            DateTimeOffset.UtcNow,
            "Compra");

        var exception = Assert.Throws<DomainException>(action);

        Assert.Equal("Transaction amount must be greater than zero.", exception.Message);
    }

    [Fact]
    public void Create_WithMoreThanTwoDecimalPlaces_ShouldThrowDomainException()
    {
        var action = () => FinancialTransaction.Create(
            10.123m,
            TransactionType.Credit,
            DateTimeOffset.UtcNow,
            "Venda");

        var exception = Assert.Throws<DomainException>(action);

        Assert.Equal(
            "Transaction amount cannot have more than two decimal places.",
            exception.Message);
    }

    [Fact]
    public void Create_WithInvalidTransactionType_ShouldThrowDomainException()
    {
        var invalidType = (TransactionType)999;

        var action = () => FinancialTransaction.Create(
            100m,
            invalidType,
            DateTimeOffset.UtcNow,
            "Venda");

        var exception = Assert.Throws<DomainException>(action);

        Assert.Equal("Transaction type is invalid.", exception.Message);
    }

    [Fact]
    public void Create_WithoutOccurrenceDate_ShouldThrowDomainException()
    {
        var action = () => FinancialTransaction.Create(
            100m,
            TransactionType.Credit,
            default,
            "Venda");

        var exception = Assert.Throws<DomainException>(action);

        Assert.Equal(
            "Transaction occurrence date is required.",
            exception.Message);
    }

    [Fact]
    public void Create_WithDescriptionLongerThanLimit_ShouldThrowDomainException()
    {
        var description = new string(
            'a',
            FinancialTransaction.MaxDescriptionLength + 1);

        var action = () => FinancialTransaction.Create(
            100m,
            TransactionType.Credit,
            DateTimeOffset.UtcNow,
            description);

        var exception = Assert.Throws<DomainException>(action);

        Assert.Equal(
            $"Transaction description cannot exceed " +
            $"{FinancialTransaction.MaxDescriptionLength} characters.",
            exception.Message);
    }

    [Fact]
    public void Create_ShouldTrimDescription()
    {
        var transaction = FinancialTransaction.Create(
            100m,
            TransactionType.Credit,
            DateTimeOffset.UtcNow,
            "  Venda no cartão  ");

        Assert.Equal("Venda no cartão", transaction.Description);
    }
}