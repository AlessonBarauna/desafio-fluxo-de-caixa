using System.Net;
using System.Net.Http.Json;
using CashFlow.Transactions.Infrastructure.Persistence;
using CashFlow.Transactions.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CashFlow.Transactions.IntegrationTests.Transactions;

public sealed class CreateTransactionTests(
    TransactionsApiFactory factory)
    : IClassFixture<TransactionsApiFactory>
{
    [Fact]
    public async Task Create_WithValidRequest_ShouldPersistTransactionAndOutbox()
    {
        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

        var request = new
        {
            Amount = 150.50m,
            Type = "Credit",
            OccurredAt = new DateTimeOffset(
                2026, 8, 10, 12, 0, 0, TimeSpan.Zero),
            Description = "Integration test"
        };

        var response = await client.PostAsJsonAsync(
            "/api/transactions",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var scope =
            factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<TransactionsDbContext>();

        var transaction = await dbContext.Transactions
            .SingleAsync();

        var outboxMessage = await dbContext.OutboxMessages
            .SingleAsync();

        Assert.Equal(150.50m, transaction.Amount);
        Assert.Equal(transaction.Id.ToString(),
            GetTransactionId(outboxMessage.Payload));
        Assert.Null(outboxMessage.ProcessedOnUtc);
    }

    [Fact]
    public async Task Create_WithInvalidAmount_ShouldReturnBadRequestWithoutPersisting()
    {
        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

        await using var beforeScope =
            factory.Services.CreateAsyncScope();

        var beforeDbContext = beforeScope.ServiceProvider
            .GetRequiredService<TransactionsDbContext>();

        var transactionsBefore =
            await beforeDbContext.Transactions.CountAsync();

        var outboxMessagesBefore =
            await beforeDbContext.OutboxMessages.CountAsync();

        var request = new
        {
            Amount = -10m,
            Type = "Debit",
            OccurredAt = DateTimeOffset.UtcNow,
            Description = "Invalid transaction"
        };

        var response = await client.PostAsJsonAsync(
            "/api/transactions",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        await using var afterScope =
            factory.Services.CreateAsyncScope();

        var afterDbContext = afterScope.ServiceProvider
            .GetRequiredService<TransactionsDbContext>();

        Assert.Equal(
            transactionsBefore,
            await afterDbContext.Transactions.CountAsync());

        Assert.Equal(
            outboxMessagesBefore,
            await afterDbContext.OutboxMessages.CountAsync());
    }

    private static string? GetTransactionId(string payload)
    {
        using var document =
            System.Text.Json.JsonDocument.Parse(payload);

        return document.RootElement
            .GetProperty("TransactionId")
            .GetGuid()
            .ToString();
    }
}