using CashFlow.Consolidation.Application.Abstractions;
using CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;
using CashFlow.Consolidation.Domain.Entities;
using CashFlow.Consolidation.Domain.Enums;

namespace CashFlow.Consolidation.UnitTests.Application;

public sealed class ConsolidateTransactionHandlerTests
{
    [Fact]
    public async Task Handle_Credit_ShouldCreateDailyBalance()
    {
        var repository = new ConsolidationRepositoryFake();
        var handler = new ConsolidateTransactionHandler(repository);

        var command = new ConsolidateTransactionCommand(
            Guid.NewGuid(),
            100m,
            TransactionType.Credit,
            new DateTimeOffset(2026, 8, 8, 10, 0, 0, TimeSpan.Zero));

        var result = await handler.HandleAsync(command);

        Assert.Equal(new DateOnly(2026, 8, 8), result.Date);
        Assert.Equal(100m, result.TotalCredits);
        Assert.Equal(0m, result.TotalDebits);
        Assert.Equal(100m, result.Balance);
        Assert.False(result.WasAlreadyProcessed);
    }

    [Fact]
    public async Task Handle_SameTransactionTwice_ShouldApplyOnlyOnce()
    {
        var repository = new ConsolidationRepositoryFake();
        var handler = new ConsolidateTransactionHandler(repository);

        var command = new ConsolidateTransactionCommand(
            Guid.NewGuid(),
            100m,
            TransactionType.Credit,
            new DateTimeOffset(2026, 8, 8, 10, 0, 0, TimeSpan.Zero));

        var firstResult = await handler.HandleAsync(command);
        var secondResult = await handler.HandleAsync(command);

        Assert.Equal(100m, firstResult.Balance);
        Assert.Equal(100m, secondResult.Balance);
        Assert.True(secondResult.WasAlreadyProcessed);
    }

    private sealed class ConsolidationRepositoryFake
        : IConsolidationRepository
    {
        private readonly Dictionary<DateOnly, DailyBalance> _balances = [];
        private readonly HashSet<Guid> _processedTransactions = [];

        public Task<DailyBalance?> GetByDateAsync(
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            _balances.TryGetValue(date, out var dailyBalance);

            return Task.FromResult(dailyBalance);
        }

        public Task<bool> HasProcessedTransactionAsync(
            Guid transactionId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _processedTransactions.Contains(transactionId));
        }

        public void AddDailyBalance(DailyBalance dailyBalance)
        {
            _balances.Add(dailyBalance.Date, dailyBalance);
        }

        public void MarkTransactionAsProcessed(Guid transactionId)
        {
            _processedTransactions.Add(transactionId);
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}