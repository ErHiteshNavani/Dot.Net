using Arithmetic.Api.Controllers;
using Arithmetic.Api.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Arithmetic.Tests;

public class ArithmeticControllerTests
{
    private static ArithmeticController CreateController()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ServerName"] = "TestServer" })
            .Build();

        return new ArithmeticController(new Calculator(NullLogger<Calculator>.Instance), configuration);
    }

    [Fact]
    public void Add_ReturnsResultAndServerName()
    {
        var response = CreateController().Add(10m, 2m);

        Assert.Equal(new CalculationResult(12m, "TestServer"), response.Value);
    }

    [Fact]
    public void Add_MissingFirstNumber_Throws() =>
        Assert.Throws<ArgumentNullException>(() => CreateController().Add(null, 2m));

    [Fact]
    public void Add_MissingSecondNumber_Throws() =>
        Assert.Throws<ArgumentNullException>(() => CreateController().Add(10m, null));
}
