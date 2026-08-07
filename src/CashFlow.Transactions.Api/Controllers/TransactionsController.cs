using CashFlow.Transactions.Api.Contracts;
using CashFlow.Transactions.Application.UseCases.CreateTransaction;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Transactions.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public sealed class TransactionsController(
    CreateTransactionHandler handler)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateTransactionResult>(
        StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync(
        CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateTransactionCommand(
            request.Amount,
            request.Type,
            request.OccurredAt,
            request.Description);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}