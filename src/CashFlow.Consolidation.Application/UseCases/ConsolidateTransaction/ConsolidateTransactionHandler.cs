using CashFlow.Consolidation.Application.Abstractions;
using CashFlow.Consolidation.Domain.Entities;
using CashFlow.Consolidation.Domain.Enums;
using CashFlow.Consolidation.Domain.Exceptions;

namespace CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;

public sealed class ConsolidateTransactionHandler(
    IConsolidationRepository repository)
{
    public async Task<ConsolidateTransactionResult> HandleAsync(
        ConsolidateTransactionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var date = DateOnly.FromDateTime(
            command.OccurredAt.UtcDateTime);

        var dailyBalance = await repository.GetByDateAsync(
            date,
            cancellationToken);

        if (await repository.HasProcessedTransactionAsync(
                command.TransactionId,
                cancellationToken))
        {
            dailyBalance ??= DailyBalance.Create(date);

            return MapResult(dailyBalance, true);
        }

        dailyBalance ??= CreateDailyBalance(date);

        switch (command.Type)
        {
            case TransactionType.Credit:
                dailyBalance.ApplyCredit(command.Amount);
                break;

            case TransactionType.Debit:
                dailyBalance.ApplyDebit(command.Amount);
                break;

            default:
                throw new ConsolidationDomainException(
                    "Transaction type is invalid.");
        }

        repository.MarkTransactionAsProcessed(command.TransactionId);

        await repository.SaveChangesAsync(cancellationToken);

        return MapResult(dailyBalance, false);
    }

    private DailyBalance CreateDailyBalance(DateOnly date)
    {
        var dailyBalance = DailyBalance.Create(date);

        repository.AddDailyBalance(dailyBalance);

        return dailyBalance;
    }

    private static ConsolidateTransactionResult MapResult(
        DailyBalance dailyBalance,
        bool wasAlreadyProcessed)
    {
        return new ConsolidateTransactionResult(
            dailyBalance.Date,
            dailyBalance.TotalCredits,
            dailyBalance.TotalDebits,
            dailyBalance.Balance,
            wasAlreadyProcessed);
    }
}