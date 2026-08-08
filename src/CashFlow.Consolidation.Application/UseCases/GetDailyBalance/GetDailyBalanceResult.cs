namespace CashFlow.Consolidation.Application.UseCases.GetDailyBalance;

public sealed record GetDailyBalanceResult(
    DateOnly Date,
    decimal TotalCredits,
    decimal TotalDebits,
    decimal Balance);