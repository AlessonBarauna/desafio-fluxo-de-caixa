using CashFlow.Consolidation.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Consolidation.Infrastructure.Persistence.Configurations;

public sealed class ProcessedTransactionConfiguration
    : IEntityTypeConfiguration<ProcessedTransaction>
{
    public void Configure(
        EntityTypeBuilder<ProcessedTransaction> builder)
    {
        builder.ToTable("processed_transactions");

        builder.HasKey(item => item.TransactionId);

        builder.Property(item => item.TransactionId)
            .ValueGeneratedNever();

        builder.Property(item => item.ProcessedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }
}