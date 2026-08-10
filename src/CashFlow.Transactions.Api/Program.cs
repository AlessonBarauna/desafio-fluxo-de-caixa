using System.Text.Json.Serialization;
using CashFlow.Transactions.Api.ExceptionHandling;
using CashFlow.Transactions.Application.Abstractions;
using CashFlow.Transactions.Application.UseCases.CreateTransaction;
using CashFlow.Transactions.Infrastructure.Persistence;
using CashFlow.Transactions.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using CashFlow.Transactions.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(
    "TransactionsDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'TransactionsDatabase' was not configured.");

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false));
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<TransactionsDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<
    ITransactionRepository,
    TransactionRepository>();

builder.Services.AddScoped<CreateTransactionHandler>();

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection(
        RabbitMqSettings.SectionName));

builder.Services.AddHostedService<OutboxPublisher>();

var app = builder.Build();

if (app.Environment.IsEnvironment("Docker"))
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<TransactionsDbContext>();

    dbContext.Database.Migrate();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment()
    || app.Environment.IsEnvironment("Docker"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Docker"))
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();

public partial class Program;