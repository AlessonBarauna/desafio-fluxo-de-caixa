namespace CashFlow.IntegrationEvents.Messaging;

public static class RabbitMqTopology
{
    public const string TransactionsExchange =
        "cashflow.transactions";

    public const string TransactionCreatedQueue =
        "cashflow.consolidation.transaction-created";

    public const string TransactionCreatedRoutingKey =
        "transaction.created";

    public const string DeadLetterExchange =
        "cashflow.dead-letter";

    public const string DeadLetterQueue =
        "cashflow.consolidation.dead-letter";

    public const string DeadLetterRoutingKey =
        "transaction.created.failed";
}