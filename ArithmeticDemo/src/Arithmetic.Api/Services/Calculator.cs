namespace Arithmetic.Api.Services;

public class Calculator : ICalculator
{
    private readonly ILogger<Calculator> _logger;

    public Calculator(ILogger<Calculator> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public decimal Add(decimal a, decimal b) => Calculate(a, b, static (x, y) => x + y);

    public decimal Subtract(decimal a, decimal b) => Calculate(a, b, static (x, y) => x - y);

    public decimal Multiply(decimal a, decimal b) => Calculate(a, b, static (x, y) => x * y);

    public decimal Divide(decimal a, decimal b)
    {
        if (b == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(b), "The divisor cannot be zero.");
        }

        return Calculate(a, b, static (x, y) => x / y);
    }

    private decimal Calculate(decimal a, decimal b, Func<decimal, decimal, decimal> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        try
        {
            return operation(a, b);
        }
        catch (OverflowException ex)
        {
            _logger.LogError(ex, "Overflow while calculating with {A} and {B}", a, b);
            throw new ArgumentOutOfRangeException("The result is outside the supported range.", ex);
        }
    }
}
