using CashFlow.Transactions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using CashFlow.Transactions.Infrastructure.Persistence.Models;

namespace CashFlow.Transactions.Infrastructure.Persistence;

public sealed class TransactionsDbContext(
    DbContextOptions<TransactionsDbContext> options)
    : DbContext(options)
{
    public DbSet<FinancialTransaction> Transactions =>
        Set<FinancialTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(TransactionsDbContext).Assembly);
    }

    public DbSet<OutboxMessage> OutboxMessages =>
    Set<OutboxMessage>();
}