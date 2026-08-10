using System.Net;
using System.Net.Http.Json;
using CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;
using CashFlow.Consolidation.Application.UseCases.GetDailyBalance;
using CashFlow.Consolidation.Domain.Enums;
using CashFlow.Consolidation.Infrastructure.Persistence;
using CashFlow.Consolidation.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.Consolidation.IntegrationTests.Consolidation;

public sealed class ConsolidationFlowTests(
    ConsolidationApiFactory factory)
    : IClassFixture<ConsolidationApiFactory>
{
    [Fact]
    public async Task ProcessSameTransactionTwice_ShouldConsolidateOnlyOnce()
    {
        var transactionId = Guid.NewGuid();
        var occurredAt = new DateTimeOffset(
            2026, 8, 10, 12, 0, 0, TimeSpan.Zero);

        await using (var scope =
            factory.Services.CreateAsyncScope())
        {
            var handler = scope.ServiceProvider
                .GetRequiredService<ConsolidateTransactionHandler>();

            var command = new ConsolidateTransactionCommand(
                transactionId,
                100m,
                TransactionType.Credit,
                occurredAt);

            await handler.HandleAsync(command);
            await handler.HandleAsync(command);
        }

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

        var response = await client.GetAsync(
            "/api/daily-balances/2026-08-10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<GetDailyBalanceResult>();

        Assert.NotNull(result);
        Assert.Equal(100m, result.TotalCredits);
        Assert.Equal(0m, result.TotalDebits);
        Assert.Equal(100m, result.Balance);

        await using var verificationScope =
            factory.Services.CreateAsyncScope();

        var dbContext = verificationScope.ServiceProvider
            .GetRequiredService<ConsolidationDbContext>();

        Assert.Equal(
            1,
            await dbContext.ProcessedTransactions
                .CountAsync(item =>
                    item.TransactionId == transactionId));
    }
}