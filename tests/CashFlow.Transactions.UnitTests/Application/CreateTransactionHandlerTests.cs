using CashFlow.Transactions.Application.Abstractions;
using CashFlow.Transactions.Application.UseCases.CreateTransaction;
using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Domain.Enums;

namespace CashFlow.Transactions.UnitTests.Application;

public sealed class CreateTransactionHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCommand_ShouldPersistAndReturnTransaction()
    {
        // Arrange
        var repository = new TransactionRepositorySpy();
        var handler = new CreateTransactionHandler(repository);

        var command = new CreateTransactionCommand(
            250.75m,
            TransactionType.Credit,
            DateTimeOffset.UtcNow,
            "Venda");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(repository.ReceivedTransaction);
        Assert.Equal(result.Id, repository.ReceivedTransaction.Id);
        Assert.Equal(command.Amount, result.Amount);
        Assert.Equal(command.Type, result.Type);
        Assert.Equal(command.OccurredAt, result.OccurredAt);
        Assert.Equal(command.Description, result.Description);
    }

    private sealed class TransactionRepositorySpy : ITransactionRepository
    {
        public FinancialTransaction? ReceivedTransaction { get; private set; }

        public Task AddAsync(
            FinancialTransaction transaction,
            CancellationToken cancellationToken = default)
        {
            ReceivedTransaction = transaction;

            return Task.CompletedTask;
        }
    }
}