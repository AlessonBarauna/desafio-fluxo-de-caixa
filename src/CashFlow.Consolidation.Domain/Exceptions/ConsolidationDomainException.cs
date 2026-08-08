namespace CashFlow.Consolidation.Domain.Exceptions;

public sealed class ConsolidationDomainException : Exception
{
    public ConsolidationDomainException(string message)
        : base(message)
    {
    }
}