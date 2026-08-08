using CashFlow.Consolidation.Domain.Entities;
using CashFlow.Consolidation.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Consolidation.Infrastructure.Persistence;

public sealed class ConsolidationDbContext(
    DbContextOptions<ConsolidationDbContext> options)
    : DbContext(options)
{
    public DbSet<DailyBalance> DailyBalances =>
        Set<DailyBalance>();

    public DbSet<ProcessedTransaction> ProcessedTransactions =>
        Set<ProcessedTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ConsolidationDbContext).Assembly);
    }
}