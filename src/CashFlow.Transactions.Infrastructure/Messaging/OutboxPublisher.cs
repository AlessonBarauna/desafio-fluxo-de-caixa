using System.Text;
using CashFlow.Transactions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using CashFlow.IntegrationEvents.Messaging;

namespace CashFlow.Transactions.Infrastructure.Messaging;

public sealed class OutboxPublisher(
    IServiceScopeFactory scopeFactory,
    IOptions<RabbitMqSettings> settings,
    ILogger<OutboxPublisher> logger)
    : BackgroundService
{
    private const int BatchSize = 100;

    private static readonly TimeSpan PollingInterval =
        TimeSpan.FromSeconds(2);

    private static readonly TimeSpan ReconnectionInterval =
        TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunPublisherAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(
                    exception,
                    "Outbox publisher disconnected. A new connection will be attempted.");

                await Task.Delay(
                    ReconnectionInterval,
                    stoppingToken);
            }
        }
    }

    private async Task RunPublisherAsync(
        CancellationToken cancellationToken)
    {
        var configuration = settings.Value;

        var connectionFactory = new ConnectionFactory
        {
            HostName = configuration.HostName,
            Port = configuration.Port,
            UserName = configuration.UserName,
            Password = configuration.Password,
            VirtualHost = configuration.VirtualHost,
            AutomaticRecoveryEnabled = true,
            TopologyRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
            ClientProvidedName = "cashflow-transactions-outbox"
        };

        await using var connection =
            await connectionFactory.CreateConnectionAsync(
                cancellationToken);

        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using var channel =
            await connection.CreateChannelAsync(
                channelOptions,
                cancellationToken);

        await DeclareTopologyAsync(channel, cancellationToken);

        logger.LogInformation(
            "Outbox publisher connected to RabbitMQ.");

        while (!cancellationToken.IsCancellationRequested)
        {
            var publishedCount = await PublishPendingMessagesAsync(
                channel,
                cancellationToken);

            if (publishedCount == 0)
            {
                await Task.Delay(
                    PollingInterval,
                    cancellationToken);
            }
        }
    }

    private static async Task DeclareTopologyAsync(
        IChannel channel,
        CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(
     RabbitMqTopology.TransactionsExchange,
     ExchangeType.Direct,
     durable: true,
     autoDelete: false,
     arguments: null,
     cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            RabbitMqTopology.DeadLetterExchange,
            ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            RabbitMqTopology.DeadLetterQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            RabbitMqTopology.DeadLetterQueue,
            RabbitMqTopology.DeadLetterExchange,
            RabbitMqTopology.DeadLetterRoutingKey,
            arguments: null,
            cancellationToken: cancellationToken);

        var queueArguments = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] =
                RabbitMqTopology.DeadLetterExchange,

            ["x-dead-letter-routing-key"] =
                RabbitMqTopology.DeadLetterRoutingKey
        };

        await channel.QueueDeclareAsync(
            RabbitMqTopology.TransactionCreatedQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: queueArguments,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            RabbitMqTopology.TransactionCreatedQueue,
            RabbitMqTopology.TransactionsExchange,
            RabbitMqTopology.TransactionCreatedRoutingKey,
            arguments: null,
            cancellationToken: cancellationToken);
    }

    private async Task<int> PublishPendingMessagesAsync(
        IChannel channel,
        CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<TransactionsDbContext>();

        var pendingMessages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOnUtc == null)
            .OrderBy(message => message.OccurredOnUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in pendingMessages)
        {
            try
            {
                var body = Encoding.UTF8.GetBytes(message.Payload);

                var properties = new BasicProperties
                {
                    ContentType = "application/json",
                    DeliveryMode = DeliveryModes.Persistent,
                    MessageId = message.Id.ToString(),
                    Type = message.Type
                };

                await channel.BasicPublishAsync(
                    RabbitMqTopology.TransactionsExchange,
                    RabbitMqTopology.TransactionCreatedRoutingKey,
                    mandatory: true,
                    basicProperties: properties,
                    body: body,
                    cancellationToken: cancellationToken);

                message.MarkAsProcessed();

                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation(
                    "Outbox message {MessageId} was published.",
                    message.Id);
            }
            catch (Exception exception)
            {
                message.RegisterFailure(exception.Message);

                await dbContext.SaveChangesAsync(cancellationToken);

                throw;
            }
        }

        return pendingMessages.Count;
    }
}