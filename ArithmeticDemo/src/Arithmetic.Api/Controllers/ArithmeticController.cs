using Arithmetic.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Arithmetic.Api.Controllers;

public record CalculationResult(decimal Result, string Server);

[ApiController]
[Route("api/arithmetic")]
public class ArithmeticController : ControllerBase
{
    private readonly ICalculator _calculator;
    private readonly string _serverName;

    public ArithmeticController(ICalculator calculator, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        ArgumentNullException.ThrowIfNull(configuration);

        _calculator = calculator;
        _serverName = configuration["ServerName"] ?? Environment.MachineName;
    }

    [HttpGet("add")]
    public ActionResult<CalculationResult> Add(decimal? a, decimal? b) => Run(a, b, _calculator.Add);

    [HttpGet("subtract")]
    public ActionResult<CalculationResult> Subtract(decimal? a, decimal? b) => Run(a, b, _calculator.Subtract);

    [HttpGet("multiply")]
    public ActionResult<CalculationResult> Multiply(decimal? a, decimal? b) => Run(a, b, _calculator.Multiply);

    [HttpGet("divide")]
    public ActionResult<CalculationResult> Divide(decimal? a, decimal? b) => Run(a, b, _calculator.Divide);

    private ActionResult<CalculationResult> Run(decimal? a, decimal? b, Func<decimal, decimal, decimal> operation)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        ArgumentNullException.ThrowIfNull(operation);

        return new CalculationResult(operation(a.Value, b.Value), _serverName);
    }
}
