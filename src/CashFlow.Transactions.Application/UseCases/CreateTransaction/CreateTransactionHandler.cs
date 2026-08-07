using CashFlow.Transactions.Application.Abstractions;
using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Application.UseCases.CreateTransaction;

public sealed class CreateTransactionHandler
{
    private readonly ITransactionRepository _repository;

    public CreateTransactionHandler(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateTransactionResult> HandleAsync(
        CreateTransactionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var transaction = FinancialTransaction.Create(
            command.Amount,
            command.Type,
            command.OccurredAt,
            command.Description);

        await _repository.AddAsync(transaction, cancellationToken);

        return new CreateTransactionResult(
            transaction.Id,
            transaction.Amount,
            transaction.Type,
            transaction.OccurredAt,
            transaction.Description,
            transaction.CreatedAt);
    }
}