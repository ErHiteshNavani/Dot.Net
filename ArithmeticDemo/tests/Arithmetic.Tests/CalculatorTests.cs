using Arithmetic.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Arithmetic.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new(NullLogger<Calculator>.Instance);

    [Fact]
    public void Add_ReturnsSum() => Assert.Equal(12m, _calculator.Add(10m, 2m));

    [Fact]
    public void Subtract_ReturnsDifference() => Assert.Equal(8m, _calculator.Subtract(10m, 2m));

    [Fact]
    public void Multiply_ReturnsProduct() => Assert.Equal(20m, _calculator.Multiply(10m, 2m));

    [Fact]
    public void Divide_ReturnsQuotient() => Assert.Equal(5m, _calculator.Divide(10m, 2m));

    [Fact]
    public void Divide_ByZero_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Divide(10m, 0m));

    [Fact]
    public void Multiply_Overflow_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Multiply(decimal.MaxValue, 2m));

    [Fact]
    public void Constructor_NullLogger_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new Calculator(null!));
}
