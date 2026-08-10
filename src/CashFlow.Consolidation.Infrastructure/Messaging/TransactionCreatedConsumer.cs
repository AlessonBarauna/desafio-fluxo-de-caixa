using System.Text.Json;
using CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;
using CashFlow.Consolidation.Domain.Exceptions;
using CashFlow.IntegrationEvents.Messaging;
using CashFlow.IntegrationEvents.Transactions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CashFlow.Consolidation.Infrastructure.Messaging;

public sealed class TransactionCreatedConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<RabbitMqSettings> settings,
    ILogger<TransactionCreatedConsumer> logger)
    : BackgroundService
{
    private static readonly TimeSpan ReconnectionInterval =
        TimeSpan.FromSeconds(5);

    private static readonly TimeSpan ProcessingRetryInterval =
        TimeSpan.FromSeconds(2);

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunConsumerAsync(stoppingToken);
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
                    "RabbitMQ consumer disconnected. A new connection will be attempted.");

                await Task.Delay(
                    ReconnectionInterval,
                    stoppingToken);
            }
        }
    }

    private async Task RunConsumerAsync(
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
            ClientProvidedName = "cashflow-consolidation-consumer"
        };

        await using var connection =
            await connectionFactory.CreateConnectionAsync(
                cancellationToken);

        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: false,
            publisherConfirmationTrackingEnabled: false,
            consumerDispatchConcurrency: 1);

        await using var channel =
            await connection.CreateChannelAsync(
                channelOptions,
                cancellationToken);

        await DeclareTopologyAsync(channel, cancellationToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 50,
            global: false,
            cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += (_, eventArgs) =>
            HandleMessageAsync(
                channel,
                eventArgs,
                cancellationToken);

        await channel.BasicConsumeAsync(
            RabbitMqTopology.TransactionCreatedQueue,
            autoAck: false,
            consumer,
            cancellationToken);

        logger.LogInformation(
            "Transaction-created consumer connected to RabbitMQ.");

        await Task.Delay(
            Timeout.InfiniteTimeSpan,
            cancellationToken);
    }

    private async Task HandleMessageAsync(
        IChannel channel,
        BasicDeliverEventArgs eventArgs,
        CancellationToken cancellationToken)
    {
        var body = eventArgs.Body.ToArray();

        try
        {
            var integrationEvent =
                JsonSerializer.Deserialize<
                    TransactionCreatedIntegrationEvent>(body)
                ?? throw new JsonException(
                    "Message payload could not be deserialized.");

            await ProcessEventAsync(
                integrationEvent,
                cancellationToken);

            await channel.BasicAckAsync(
                eventArgs.DeliveryTag,
                multiple: false,
                cancellationToken);

            logger.LogInformation(
                "Transaction {TransactionId} was consolidated.",
                integrationEvent.TransactionId);
        }
        catch (Exception exception)
            when (exception is JsonException
                  or ConsolidationDomainException)
        {
            logger.LogError(
                exception,
                "Invalid message was sent to the dead-letter queue.");

            await channel.BasicRejectAsync(
                eventArgs.DeliveryTag,
                requeue: false,
                cancellationToken);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Closing the channel returns the unacknowledged message to the queue.
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Transaction could not be consolidated and will be retried.");

            await Task.Delay(
                ProcessingRetryInterval,
                cancellationToken);

            await channel.BasicNackAsync(
                eventArgs.DeliveryTag,
                multiple: false,
                requeue: true,
                cancellationToken);
        }
    }

    private async Task ProcessEventAsync(
        TransactionCreatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();

        var handler = scope.ServiceProvider
            .GetRequiredService<ConsolidateTransactionHandler>();

        var transactionType = integrationEvent.Type switch
        {
            IntegrationTransactionType.Credit =>
                Domain.Enums.TransactionType.Credit,

            IntegrationTransactionType.Debit =>
                Domain.Enums.TransactionType.Debit,

            _ => throw new ConsolidationDomainException(
                "Transaction type is invalid.")
        };

        var command = new ConsolidateTransactionCommand(
            integrationEvent.TransactionId,
            integrationEvent.Amount,
            transactionType,
            integrationEvent.OccurredAt);

        await handler.HandleAsync(command, cancellationToken);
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
}