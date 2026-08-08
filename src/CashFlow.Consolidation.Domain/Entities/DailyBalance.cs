using CashFlow.Consolidation.Domain.Exceptions;

namespace CashFlow.Consolidation.Domain.Entities;

public sealed class DailyBalance
{
    private DailyBalance()
    {
    }

    private DailyBalance(DateOnly date)
    {
        Date = date;
    }

    public DateOnly Date { get; private set; }

    public decimal TotalCredits { get; private set; }

    public decimal TotalDebits { get; private set; }

    public decimal Balance => TotalCredits - TotalDebits;

    public static DailyBalance Create(DateOnly date)
    {
        if (date == default)
        {
            throw new ConsolidationDomainException(
                "Daily balance date is required.");
        }

        return new DailyBalance(date);
    }

    public void ApplyCredit(decimal amount)
    {
        ValidateAmount(amount);

        TotalCredits += amount;
    }

    public void ApplyDebit(decimal amount)
    {
        ValidateAmount(amount);

        TotalDebits += amount;
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ConsolidationDomainException(
                "Transaction amount must be greater than zero.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ConsolidationDomainException(
                "Transaction amount cannot have more than two decimal places.");
        }
    }
}