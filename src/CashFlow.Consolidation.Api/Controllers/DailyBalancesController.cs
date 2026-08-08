using CashFlow.Consolidation.Application.UseCases.GetDailyBalance;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Consolidation.Api.Controllers;

[ApiController]
[Route("api/daily-balances")]
public sealed class DailyBalancesController(
    GetDailyBalanceHandler handler)
    : ControllerBase
{
    [HttpGet("{date}")]
    [ProducesResponseType<GetDailyBalanceResult>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetDailyBalanceQuery(date),
            cancellationToken);

        if (result is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Daily balance not found",
                Detail = $"No daily balance was found for {date:yyyy-MM-dd}."
            });
        }

        return Ok(result);
    }
}