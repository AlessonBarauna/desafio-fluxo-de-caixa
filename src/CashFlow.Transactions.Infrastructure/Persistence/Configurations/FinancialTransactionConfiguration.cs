using CashFlow.Transactions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Transactions.Infrastructure.Persistence.Configurations;

public sealed class FinancialTransactionConfiguration
    : IEntityTypeConfiguration<FinancialTransaction>
{
    public void Configure(
        EntityTypeBuilder<FinancialTransaction> builder)
    {
        builder.ToTable("financial_transactions");

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Id)
            .ValueGeneratedNever();

        builder.Property(transaction => transaction.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(transaction => transaction.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(transaction => transaction.OccurredAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(transaction => transaction.Description)
            .HasMaxLength(FinancialTransaction.MaxDescriptionLength);

        builder.Property(transaction => transaction.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }
}