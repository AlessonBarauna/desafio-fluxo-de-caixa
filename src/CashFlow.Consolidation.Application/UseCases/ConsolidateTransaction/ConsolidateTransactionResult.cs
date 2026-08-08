namespace CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;

public sealed record ConsolidateTransactionResult(
    DateOnly Date,
    decimal TotalCredits,
    decimal TotalDebits,
    decimal Balance,
    bool WasAlreadyProcessed);