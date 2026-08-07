using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Application.Abstractions;

public interface ITransactionRepository
{
    Task AddAsync(
        FinancialTransaction transaction,
        CancellationToken cancellationToken = default);
}