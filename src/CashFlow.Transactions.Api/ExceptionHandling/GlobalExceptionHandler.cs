using CashFlow.Transactions.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Transactions.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is DomainException domainException)
        {
            await WriteProblemDetailsAsync(
                httpContext,
                StatusCodes.Status400BadRequest,
                "Business rule validation failed",
                domainException.Message,
                cancellationToken);

            return true;
        }

        logger.LogError(
            exception,
            "An unexpected error occurred while processing the request.");

        await WriteProblemDetailsAsync(
            httpContext,
            StatusCodes.Status500InternalServerError,
            "An unexpected error occurred",
            "The server could not process the request.",
            cancellationToken);

        return true;
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext httpContext,
        int statusCode,
        string title,
        string detail,
        CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);
    }
}