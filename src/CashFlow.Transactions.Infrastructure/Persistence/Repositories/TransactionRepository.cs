using CashFlow.Transactions.Application.Abstractions;
using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository(
    TransactionsDbContext dbContext)
    : ITransactionRepository
{
    public async Task AddAsync(
        FinancialTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Transactions.AddAsync(
            transaction,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}