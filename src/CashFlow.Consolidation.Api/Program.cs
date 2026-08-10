using CashFlow.Consolidation.Api.ExceptionHandling;
using CashFlow.Consolidation.Application.Abstractions;
using CashFlow.Consolidation.Application.UseCases.ConsolidateTransaction;
using CashFlow.Consolidation.Application.UseCases.GetDailyBalance;
using CashFlow.Consolidation.Infrastructure.Persistence;
using CashFlow.Consolidation.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using CashFlow.Consolidation.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(
    "ConsolidationDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'ConsolidationDatabase' was not configured.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<ConsolidationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<
    IConsolidationRepository,
    ConsolidationRepository>();

builder.Services.AddScoped<ConsolidateTransactionHandler>();
builder.Services.AddScoped<GetDailyBalanceHandler>();

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection(
        RabbitMqSettings.SectionName));

builder.Services.AddHostedService<TransactionCreatedConsumer>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program;