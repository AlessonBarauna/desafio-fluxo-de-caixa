using CashFlow.Consolidation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Consolidation.Infrastructure.Persistence.Configurations;

public sealed class DailyBalanceConfiguration
    : IEntityTypeConfiguration<DailyBalance>
{
    public void Configure(EntityTypeBuilder<DailyBalance> builder)
    {
        builder.ToTable("daily_balances");

        builder.HasKey(dailyBalance => dailyBalance.Date);

        builder.Property(dailyBalance => dailyBalance.Date)
            .HasColumnType("date")
            .ValueGeneratedNever();

        builder.Property(dailyBalance => dailyBalance.TotalCredits)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(dailyBalance => dailyBalance.TotalDebits)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Ignore(dailyBalance => dailyBalance.Balance);
    }
}