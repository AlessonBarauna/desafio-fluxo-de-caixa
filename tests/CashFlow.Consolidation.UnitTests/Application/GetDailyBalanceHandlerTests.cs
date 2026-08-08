using CashFlow.Consolidation.Application.Abstractions;
using CashFlow.Consolidation.Application.UseCases.GetDailyBalance;
using CashFlow.Consolidation.Domain.Entities;

namespace CashFlow.Consolidation.UnitTests.Application;

public sealed class GetDailyBalanceHandlerTests
{
    [Fact]
    public async Task Handle_WithExistingDate_ShouldReturnBalance()
    {
        var date = new DateOnly(2026, 8, 8);
        var dailyBalance = DailyBalance.Create(date);
        dailyBalance.ApplyCredit(500m);
        dailyBalance.ApplyDebit(125.50m);

        var repository = new ConsolidationRepositoryStub(
            dailyBalance);

        var handler = new GetDailyBalanceHandler(repository);

        var result = await handler.HandleAsync(
            new GetDailyBalanceQuery(date));

        Assert.NotNull(result);
        Assert.Equal(date, result.Date);
        Assert.Equal(500m, result.TotalCredits);
        Assert.Equal(125.50m, result.TotalDebits);
        Assert.Equal(374.50m, result.Balance);
    }

    [Fact]
    public async Task Handle_WithUnknownDate_ShouldReturnNull()
    {
        var repository = new ConsolidationRepositoryStub(null);
        var handler = new GetDailyBalanceHandler(repository);

        var result = await handler.HandleAsync(
            new GetDailyBalanceQuery(
                new DateOnly(2026, 8, 8)));

        Assert.Null(result);
    }

    private sealed class ConsolidationRepositoryStub(
        DailyBalance? dailyBalance)
        : IConsolidationRepository
    {
        public Task<DailyBalance?> GetByDateAsync(
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                dailyBalance?.Date == date ? dailyBalance : null);
        }

        public Task<bool> HasProcessedTransactionAsync(
            Guid transactionId,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public void AddDailyBalance(DailyBalance dailyBalance)
        {
            throw new NotSupportedException();
        }

        public void MarkTransactionAsProcessed(Guid transactionId)
        {
            throw new NotSupportedException();
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}