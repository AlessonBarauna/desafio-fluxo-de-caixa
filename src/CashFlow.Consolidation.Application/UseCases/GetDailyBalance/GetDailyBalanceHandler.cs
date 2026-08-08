using CashFlow.Consolidation.Application.Abstractions;

namespace CashFlow.Consolidation.Application.UseCases.GetDailyBalance;

public sealed class GetDailyBalanceHandler(
    IConsolidationRepository repository)
{
    public async Task<GetDailyBalanceResult?> HandleAsync(
        GetDailyBalanceQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var dailyBalance = await repository.GetByDateAsync(
            query.Date,
            cancellationToken);

        if (dailyBalance is null)
        {
            return null;
        }

        return new GetDailyBalanceResult(
            dailyBalance.Date,
            dailyBalance.TotalCredits,
            dailyBalance.TotalDebits,
            dailyBalance.Balance);
    }
}