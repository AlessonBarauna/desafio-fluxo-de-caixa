using CashFlow.Consolidation.Domain.Entities;
using CashFlow.Consolidation.Domain.Exceptions;

namespace CashFlow.Consolidation.UnitTests.Domain;

public sealed class DailyBalanceTests
{
    [Fact]
    public void Create_WithValidDate_ShouldStartWithZeroValues()
    {
        var date = new DateOnly(2026, 8, 8);

        var dailyBalance = DailyBalance.Create(date);

        Assert.Equal(date, dailyBalance.Date);
        Assert.Equal(0m, dailyBalance.TotalCredits);
        Assert.Equal(0m, dailyBalance.TotalDebits);
        Assert.Equal(0m, dailyBalance.Balance);
    }

    [Fact]
    public void ApplyCredit_ShouldIncreaseCreditsAndBalance()
    {
        var dailyBalance = DailyBalance.Create(
            new DateOnly(2026, 8, 8));

        dailyBalance.ApplyCredit(100m);
        dailyBalance.ApplyCredit(50.25m);

        Assert.Equal(150.25m, dailyBalance.TotalCredits);
        Assert.Equal(0m, dailyBalance.TotalDebits);
        Assert.Equal(150.25m, dailyBalance.Balance);
    }

    [Fact]
    public void ApplyDebit_ShouldIncreaseDebitsAndReduceBalance()
    {
        var dailyBalance = DailyBalance.Create(
            new DateOnly(2026, 8, 8));

        dailyBalance.ApplyCredit(100m);
        dailyBalance.ApplyDebit(130m);

        Assert.Equal(100m, dailyBalance.TotalCredits);
        Assert.Equal(130m, dailyBalance.TotalDebits);
        Assert.Equal(-30m, dailyBalance.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10.123)]
    public void ApplyCredit_WithInvalidAmount_ShouldThrowException(
        decimal invalidAmount)
    {
        var dailyBalance = DailyBalance.Create(
            new DateOnly(2026, 8, 8));

        var action = () => dailyBalance.ApplyCredit(invalidAmount);

        Assert.Throws<ConsolidationDomainException>(action);
    }

    [Fact]
    public void Create_WithoutDate_ShouldThrowException()
    {
        var action = () => DailyBalance.Create(default);

        Assert.Throws<ConsolidationDomainException>(action);
    }
}